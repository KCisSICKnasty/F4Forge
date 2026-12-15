#include "form_persistence.h"
#include "engine.h"
#include "../game_events/runtime.h"
#include "../saves/native_store.h"
#include <RE/L/LoadingMenu.h>
#include <REX/REX.h>

namespace f4forge::forms {
namespace {

constexpr std::string_view archiveOwner = "F4Forge.Forms";
constexpr std::uint32_t playerId = 0x14;

std::string RecordKey(std::uint32_t id)
{
    return "record." + std::to_string(id);
}

void ReportFailure(std::uint32_t id, std::string_view reason)
{
    REX::ERROR("Form restoration failed for {:08X}: {}", id, reason);
}

}

FormPersistence::FormPersistence(Channel& channel, std::shared_ptr<FormCreationRegistry> registry) :
    channel_(channel), routes_(channel), registry_(std::move(registry)), serializer_(CreateDataSerializer())
{}

FormPersistence::~FormPersistence()
{
    for (auto registration : subscriptions_) {
        channel_.Events().Unsubscribe(registration);
    }
}

void FormPersistence::Watch(std::string event, EventChannel::Handler handler)
{
    subscriptions_.reserve(subscriptions_.size() + 1);
    const auto registration = channel_.Events().Subscribe(std::move(event),
        [weak = weak_from_this(), handler = std::move(handler)](const DataValue& data) {
            if (const auto owner = weak.lock()) {
                handler(data);
            }
        });
    subscriptions_.push_back(registration);
}

void FormPersistence::Start()
{
    const auto reset = [this](const DataValue&) {
        ++generation_;
        pending_ = false;
    };
    Watch("game.save.loading", reset);
    Watch("game.new", reset);
    Watch("game.save.loaded", [this](const DataValue& data) {
        if (data.at("success").get<bool>()) {
            pending_ = true;
            ScheduleRestore();
        }
    });
    Watch("game.menu.changed", [this](const DataValue& data) {
        if (pending_ && data.at("menuName") == "LoadingMenu" && !data.at("opening").get<bool>()) {
            ScheduleRestore();
        }
    });
    Watch("game.save.saving", [this](const DataValue&) {
        if (!pending_ && threading::IsGameThread()) {
            CaptureAll();
        }
    });
    Watch("game.container.changed", [this](const DataValue& data) {
        const auto item = data.at("itemFormId").get<std::uint32_t>();
        if (!IsCreatedFormId(item) || pending_) {
            return;
        }
        const auto from = data.at("oldContainerFormId").get<std::uint32_t>();
        const auto to = data.at("newContainerFormId").get<std::uint32_t>();
        const auto generation = generation_.load();
        // The inventory may still be locked by the engine in this callback.
        threading::Queue([weak = weak_from_this(), generation, item, from, to] {
            const auto owner = weak.lock();
            if (owner && generation == owner->generation_ && !owner->pending_) {
                owner->SelectSession();
                owner->Capture(item, from);
                owner->Capture(item, to);
            }
        });
    });
}

void FormPersistence::SelectSession()
{
    const auto current = World().Require();
    if (current != session_) {
        records_.clear();
        session_ = current;
    }
}

void FormPersistence::Add(const FormType& type)
{
    if (type.signature.size() != 4 || !type.create || !types_.emplace(type.signature, type).second) {
        throw std::logic_error("Invalid or duplicate form type: " + type.signature);
    }
    routes_.Add(type.route, [weak = weak_from_this(), signature = type.signature](const DataValue& args) {
        const auto owner = weak.lock();
        if (!owner) {
            throw std::runtime_error("Form registration is shutting down.");
        }
        owner->SelectSession();
        if (owner->pending_) {
            throw std::runtime_error("Wait for persistent form restoration to finish.");
        }
        const auto& definition = owner->types_.at(signature);
        const FormDeclaration request(args);
        const auto persistent = request.lifetime == "Persistent";
        if (persistent) {
            saves::CheckPluginId(request.plugin);
            ArchivedForm draft{signature, args, {}, nullptr, definition.archive};
            draft.References([&](const DataValue& value) {
                const auto id = static_cast<std::uint32_t>(ReadUnsigned(value, "reference", UINT32_MAX));
                if (IsCreatedFormId(id) && !owner->records_.contains(id)) {
                    throw std::invalid_argument("Persistent definitions require persistent form dependencies.");
                }
            });
        }
        const auto result = definition.create(*owner->registry_, args);
        if (persistent) {
            owner->Record(signature, args, RequiredFormId(result, "formId"));
        }
        return result;
    });
}

void FormPersistence::Record(const std::string& type, const DataValue& args, std::uint32_t id)
{
    if (records_.contains(id)) {
        return;
    }
    ArchivedForm record{type, args, {}, nullptr, types_.at(type).archive};
    record.declaration["savedFormId"] = id;
    record.declaration.erase("referenceSession");
    Store(record);
    records_.emplace(id, std::move(record));
}

void FormPersistence::Store(const ArchivedForm& record)
{
    const auto bytes = serializer_->Serialize(record.Encode());
    saves::NativeStore().Set(archiveOwner, RecordKey(record.Id()), saves::Bytes(bytes.begin(), bytes.end()));
}

FormRecords FormPersistence::Read()
{
    FormRecords records;
    auto& store = saves::NativeStore();
    for (const auto& key : store.Keys(archiveOwner)) {
        if (!key.starts_with("record.")) {
            continue;
        }
        try {
            const auto bytes = store.Get(archiveOwner, key);
            if (!bytes) {
                continue;
            }
            const std::string input(bytes->begin(), bytes->end());
            const auto decoded = serializer_->Deserialize(input);
            const auto signature = ReadFormTextField(decoded, "type", 4);
            const auto& type = types_.at(signature);
            auto record = ArchivedForm::Decode(decoded, type.archive);
            const auto id = record.Id();
            if (key != RecordKey(id)) {
                throw std::invalid_argument("Unknown record type or mismatched archive key.");
            }
            saves::CheckPluginId(FormDeclaration(record.declaration).plugin);
            record.References([&](DataValue& value) {
                const auto reference = static_cast<std::uint32_t>(ReadUnsigned(value, "reference", UINT32_MAX));
                value = Resolve(reference);
            });
            if (type.archive.visitState && !record.state.is_null()) {
                type.archive.visitState(record.state, [&](DataValue& value) {
                    value = Resolve(value.get<std::uint32_t>());
                });
            }
            OwnerCounts owners;
            for (const auto& [owner, count] : record.inventory) {
                if (const auto mapped = saves::ResolveSavedFormId(owner)) {
                    owners.emplace(*mapped, count);
                }
            }
            record.inventory = std::move(owners);
            records.emplace(id, std::move(record));
        } catch (const std::exception& error) {
            REX::ERROR("Skipped saved form {}: {}", key, error.what());
        }
    }
    return records;
}

std::uint32_t FormPersistence::Resolve(std::uint32_t id)
{
    if (IsCreatedFormId(id)) {
        return id;
    }
    const auto mapped = saves::ResolveSavedFormId(id);
    if (!mapped || *mapped == 0) {
        throw std::invalid_argument("A saved form dependency could not be resolved.");
    }
    return *mapped;
}

void FormPersistence::ScheduleRestore()
{
    const auto generation = generation_.load();
    threading::Queue([weak = weak_from_this(), generation] {
        const auto owner = weak.lock();
        if (!owner || generation != owner->generation_ || !owner->pending_) {
            return;
        }
        const auto* ui = RE::UI::GetSingleton();
        if (ui != nullptr && ui->GetMenuOpen<RE::LoadingMenu>()) {
            return;
        }
        owner->Restore();
    });
}

void FormPersistence::Restore()
{
    SelectSession();
    pending_ = false;
    auto saved = Read();
    RestoreInOrder(saved, [&](ArchivedForm& record) {
        auto args = record.declaration;
        if (HasFormField(args, "sourceId")) {
            args["sourceSession"] = session_;
        }
        args["referenceSession"] = session_;
        const auto& type = types_.at(record.type);
        if (type.matches && type.matches(record)) {
            registry_->GetOrCreate(session_, FormDeclaration(args), record.type, args.at("fields"), [&] {
                return record.Id();
            });
        } else {
            const auto result = type.create(*registry_, args);
            if (RequiredFormId(result, "formId") != record.Id()) {
                throw std::runtime_error("Restoration returned an unexpected form ID.");
            }
        }
        records_.insert_or_assign(record.Id(), record);
        Store(record);
    }, ReportFailure);
    for (const auto& [id, record] : records_) {
        try {
            const auto& type = types_.at(record.type);
            if (type.restore && !record.state.is_null()) {
                type.restore(record, records_);
            }
            RestoreInventory(record);
        } catch (const std::exception& error) {
            ReportFailure(id, error.what());
        }
    }
    REX::INFO("Restored {} persistent forms from {} saved declarations.", records_.size(), saved.size());
    channel_.Events().Publish("game.forms.restored", {{"session", session_}, {"restored", records_.size()}});
}

void FormPersistence::Capture(std::uint32_t itemId, std::uint32_t ownerId)
{
    const auto found = records_.find(itemId);
    if (ownerId == 0 || found == records_.end()) {
        return;
    }
    const auto resolve = types_.at(found->second.type).inventoryItem;
    if (!resolve) {
        return;
    }
    auto* item = resolve(itemId);
    const RE::NiPointer<RE::TESObjectREFR> owner(RE::TESForm::GetFormByID<RE::TESObjectREFR>(ownerId));
    if (!item || !owner || owner->IsDeleted()) {
        return;
    }
    auto& record = found->second;
    const auto count = owner->GetInventoryObjectCount(item);
    if (count == 0) {
        if (!record.inventory.erase(ownerId)) {
            return;
        }
    } else {
        if (record.inventory.contains(ownerId) && record.inventory.at(ownerId) == count) {
            return;
        }
        record.inventory[ownerId] = count;
    }
    Store(record);
}

void FormPersistence::CaptureAll()
{
    SelectSession();
    for (auto& [id, record] : records_) {
        const auto& type = types_.at(record.type);
        if (type.capture) {
            record.state = type.capture(record);
            Store(record);
        }
        if (!type.inventoryItem) {
            continue;
        }
        const auto previous = record.inventory;
        Capture(id, playerId);
        for (const auto& entry : previous) {
            if (entry.first != playerId) {
                Capture(id, entry.first);
            }
        }
    }
}

void FormPersistence::RestoreInventory(const ArchivedForm& record)
{
    const auto resolve = types_.at(record.type).inventoryItem;
    if (!resolve || record.inventory.empty()) {
        return;
    }
    auto* item = resolve(record.Id());
    if (item == nullptr) {
        throw std::runtime_error("The restored inventory item is unavailable.");
    }
    for (const auto& [ownerId, expected] : record.inventory) {
        const RE::NiPointer<RE::TESObjectREFR> owner(RE::TESForm::GetFormByID<RE::TESObjectREFR>(ownerId));
        if (!owner || owner->IsDeleted()) {
            REX::WARN("Cannot resolve inventory owner {:08X} for {:08X}.", ownerId, record.Id());
            continue;
        }
        const auto missing = MissingItems(expected, owner->GetInventoryObjectCount(item));
        if (missing > 0) {
            owner->AddObjectToContainer(item, {}, static_cast<std::int32_t>(missing), nullptr, RE::ITEM_REMOVE_REASON::kNone);
        }
    }
}

}
