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

DataValue CurrentState(const ArchivedForm& record)
{
    if (record.type == "GLOB") {
        if (const auto* global = RE::TESForm::GetFormByID<RE::TESGlobal>(record.Id())) {
            return global->value;
        }
    } else if (record.type == "FLST") {
        if (const auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id())) {
            auto entries = DataValue::array();
            list->ForEachForm([&](const RE::TESForm* entry) {
                entries.push_back(entry->GetFormID());
                return RE::BSContainer::ForEachResult::kContinue;
            });
            return entries;
        }
    }
    return record.state;
}

bool MatchesLoadedList(const ArchivedForm& record)
{
    if (record.type != "FLST" || !record.state.is_array() || record.state.empty()) {
        return false;
    }
    auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id());
    if (!list || list->IsDeleted() || !list->IsCreated()) {
        return false;
    }

    // The engine can restore script-added lists itself. Compare raw IDs since
    // some of their targets may still be waiting for a factory in this pass.
    auto ids = DataValue::array();
    for (const auto* entry : list->arrayOfForms) {
        if (!entry) {
            return false;
        }
        ids.push_back(entry->GetFormID());
    }
    if (list->scriptAddedTempForms) {
        for (const auto id : *list->scriptAddedTempForms) {
            ids.push_back(id);
        }
    }
    return ids == record.state;
}

void ApplyState(const ArchivedForm& record, const FormRecords& restored)
{
    if (record.state.is_null()) {
        return;
    }
    if (record.type == "GLOB") {
        if (auto* global = RE::TESForm::GetFormByID<RE::TESGlobal>(record.Id())) {
            global->value = record.state.get<float>();
        }
    } else if (record.type == "FLST" && !MatchesLoadedList(record)) {
        auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id());
        if (!list) {
            throw std::runtime_error("Restored list is missing.");
        }
        // Materialize links only after all declarations exist, including mutual list references.
        RE::BSTArray<RE::TESForm*> entries;
        for (const auto& value : record.state) {
            const auto id = value.get<std::uint32_t>();
            if (IsCreatedFormId(id) && !restored.contains(id)) {
                continue;
            }
            if (auto* entry = RE::TESForm::GetFormByID(id); entry && !entry->IsDeleted()) {
                entries.push_back(entry);
            }
        }
        list->arrayOfForms = std::move(entries);
        if (list->scriptAddedTempForms) {
            list->scriptAddedTempForms->clear();
        }
        list->scriptAddedFormCount = 0;
    }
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

void FormPersistence::Add(std::string signature, std::string route, Channel::Handler create)
{
    factories_.emplace(signature, create);
    routes_.Add(std::move(route), [weak = weak_from_this(), signature, create](const DataValue& args) {
        const auto owner = weak.lock();
        if (!owner) {
            throw std::runtime_error("Form registration is shutting down.");
        }
        owner->SelectSession();
        if (owner->pending_) {
            throw std::runtime_error("Wait for persistent form restoration to finish.");
        }
        const FormDeclaration request(args);
        const auto persistent = request.lifetime == "Persistent";
        if (persistent) {
            saves::CheckPluginId(request.plugin);
            ArchivedForm draft{signature, args, {}};
            draft.References([&](const DataValue& value) {
                const auto id = static_cast<std::uint32_t>(ReadUnsigned(value, "reference", UINT32_MAX));
                if (IsCreatedFormId(id) && !owner->records_.contains(id)) {
                    throw std::invalid_argument("Persistent definitions require persistent form dependencies.");
                }
            });
        }
        const auto result = create(args);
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
    ArchivedForm record{type, args, {}};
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
            auto record = ArchivedForm::Decode(serializer_->Deserialize(input));
            const auto id = record.Id();
            if (key != RecordKey(id) || !factories_.contains(record.type)) {
                throw std::invalid_argument("Unknown record type or mismatched archive key.");
            }
            saves::CheckPluginId(FormDeclaration(record.declaration).plugin);
            if (record.type == "COBJ") {
                static_cast<void>(RecipeFields(record.declaration.at("fields")));
            }
            record.References([&](DataValue& value) {
                const auto reference = static_cast<std::uint32_t>(ReadUnsigned(value, "reference", UINT32_MAX));
                value = Resolve(reference);
            });
            if (record.type == "FLST" && record.state.is_array()) {
                for (auto& value : record.state) {
                    value = Resolve(value.get<std::uint32_t>());
                }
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
        if (MatchesLoadedList(record)) {
            registry_->GetOrCreate(session_, FormDeclaration(args), record.type, args.at("fields"), [&] {
                return record.Id();
            });
        } else {
            const auto result = factories_.at(record.type)(args);
            if (RequiredFormId(result, "formId") != record.Id()) {
                throw std::runtime_error("Restoration returned an unexpected form ID.");
            }
        }
        records_.insert_or_assign(record.Id(), record);
        Store(record);
    }, ReportFailure);
    for (const auto& [id, record] : records_) {
        try {
            ApplyState(record, records_);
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
    if (ownerId == 0 || found == records_.end() || found->second.type != "MISC") {
        return;
    }
    auto* item = RE::TESForm::GetFormByID<RE::TESObjectMISC>(itemId);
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
        if (record.type == "FLST" || record.type == "GLOB") {
            record.state = CurrentState(record);
            Store(record);
        }
        if (record.type != "MISC") {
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
    if (record.type != "MISC" || record.inventory.empty()) {
        return;
    }
    auto* item = RE::TESForm::GetFormByID<RE::TESObjectMISC>(record.Id());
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
