#include "loadout_routes.h"
#include "../inventory/stacks.h"
#include "../forms/engine.h"
#include "components.h"
#include <F4SE/Version.h>
#include <RE/E/ExtraInstanceData.h>
#include <cstring>

namespace f4forge::actors::items {
namespace {

using Actor = RE::Actor;
using Index = RE::BGSEquipIndex;
using Weapon = RE::BGSObjectInstanceT<RE::TESObjectWEAP>;

template<class T>
T* LiveForm(std::uint32_t id)
{
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted()) {
        throw std::invalid_argument("The form is missing, deleted or of the wrong type.");
    }
    return form;
}

void RequireCarryable(RE::TESBoundObject& item)
{
    const auto* light = item.As<RE::TESObjectLIGH>();
    constexpr std::uint32_t carryable = 0x2;
    if (!inventory::IsInventoryItem(item.GetFormType(), light && (light->data.flags & carryable) != 0)) {
        throw std::invalid_argument("Expected a carryable inventory item.");
    }
}

std::int32_t AvailableCount(const RE::TESObjectREFR& reference)
{
    const auto extra = reference.extraList;
    if (!extra) {
        return 1;
    }
    const RE::BSAutoReadLock lock(extra->extraRWLock);
    const auto* count = extra->extraData.GetByType(RE::EXTRA_DATA_TYPE::kCount);
    if (count == nullptr) {
        return 1;
    }
    // CommonLib exposes SetCount but omits ExtraCount. In 1.11.240 SetCount
    // writes the signed 16-bit value directly after the BSExtraData base.
    static_assert(sizeof(RE::BSExtraData) == 0x18);
    static_assert(RE::EXTRA_DATA_TYPE::kCount == 0x24);
    if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
        throw std::runtime_error("World stack counts are verified only for Fallout 4 1.11.240.");
    }
    std::int16_t value = 0;
    std::memcpy(&value, reinterpret_cast<const std::byte*>(count) + sizeof(RE::BSExtraData), sizeof(value));
    return value;
}

RE::BGSObjectInstance Equipped(Actor& actor, Index index)
{
    RE::BGSObjectInstance result(nullptr, nullptr);
    if (actor.GetEquippedItem(&result, index) != &result) {
        throw std::runtime_error("The engine did not return the requested equipment snapshot.");
    }
    if (result.object && result.object->IsDeleted()) {
        throw std::runtime_error("The equipped item no longer exists.");
    }
    return result;
}

// Slot keys and inventory stack positions are different. Match by the engine's
// instance identity and refuse to guess between identical equipped stacks.
std::optional<inventory::InventoryStack> MatchEquipped(Actor& actor, const RE::BGSObjectInstance& object)
{
    auto* base = object.object->As<RE::TESBoundObject>();
    if (base == nullptr) {
        return std::nullopt;
    }
    const auto item = inventory::FindItem(actor, base);
    if (!item) {
        return std::nullopt;
    }
    std::optional<inventory::InventoryStack> match;
    std::uint32_t index = 0;
    for (auto* stack = item->stackData.get(); stack != nullptr; stack = stack->nextStack.get(), ++index) {
        if (!stack->IsEquipped() || item->GetInstanceData(index) != object.instanceData.get()) {
            continue;
        }
        if (match) {
            return std::nullopt;
        }
        match = inventory::InventoryStack{base->GetFormID(), index, inventory::StateOf(*stack),
            [copy = *item, index] { return inventory::StackDetails(copy, index); }};
    }
    return match;
}

struct Engine {
    using Actor = RE::Actor;
    using Index = RE::BGSEquipIndex;
    using Point = RE::NiPoint3;
    using GunState = RE::GUN_STATE;
    using PackageType = RE::PACKAGE_OBJECT_TYPE;
    using EquipParams = RE::ObjectEquipParams;

    static RE::NiPointer<Actor> RequireActor(std::uint32_t id)
    {
        RE::NiPointer<Actor> actor(LiveForm<Actor>(id));
        auto* base = actor->GetObjectReference();
        if (base == nullptr || base->IsDeleted() || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_) {
            throw std::runtime_error("The actor has no valid NPC base definition.");
        }
        return actor;
    }

    static RE::TESBoundObject* RequireObject(std::uint32_t id)
    {
        return LiveForm<RE::TESBoundObject>(id);
    }

    static RE::TESBoundObject* RequireItem(std::uint32_t id)
    {
        auto* item = RequireObject(id);
        RequireCarryable(*item);
        return item;
    }

    static RE::AlchemyItem* RequirePotion(std::uint32_t id)
    {
        return LiveForm<RE::AlchemyItem>(id);
    }

    static RE::TESAmmo* RequireAmmo(std::uint32_t id)
    {
        return LiveForm<RE::TESAmmo>(id);
    }

    static DataValue Describe(RE::TESForm* form)
    {
        return forms::Describe(form);
    }

    static RE::NiPointer<RE::TESObjectREFR> RequirePickup(std::uint32_t id, std::int32_t count)
    {
        RE::NiPointer<RE::TESObjectREFR> target(LiveForm<RE::TESObjectREFR>(id));
        auto* base = target->GetObjectReference();
        if (base == nullptr || base->IsDeleted() || target->As<Actor>() != nullptr) {
            throw std::invalid_argument("Expected a live world item.");
        }
        RequireCarryable(*base);
        if (count > AvailableCount(*target)) {
            throw std::invalid_argument("The pickup count exceeds the world stack.");
        }
        return target;
    }

    static inventory::StackState RequireStack(Actor& actor, RE::TESBoundObject& item,
        const inventory::ItemInstance& instance)
    {
        const auto copy = inventory::FindItem(actor, &item);
        const auto* stack = copy ? inventory::StackAt(*copy, instance.stackIndex) : nullptr;
        if (stack == nullptr || stack->GetCount() == 0) {
            throw std::runtime_error("The selected stack no longer exists.");
        }
        const auto state = inventory::StateOf(*stack);
        if (inventory::Fingerprint(state) != instance.fingerprint) {
            throw std::runtime_error("The inventory item changed. Read the inventory again.");
        }
        return state;
    }

    struct DropStack {
        inventory::StackState state;
        RE::BSTSmartPointer<RE::TBO_InstanceData> instance;
    };

    static std::vector<DropStack> DropStacks(Actor& actor, RE::TESBoundObject& item)
    {
        const auto copy = inventory::FindItem(actor, &item);
        if (!copy) {
            throw std::runtime_error("The item is no longer in the actor's inventory.");
        }
        // Walk the linked list once and pin each instance until the drop completes.
        std::vector<DropStack> result;
        for (auto* stack = copy->stackData.get(); stack != nullptr; stack = stack->nextStack.get()) {
            DropStack entry{inventory::StateOf(*stack), {}};
            if (stack->extra) {
                const auto* extra = stack->extra->GetByType<RE::ExtraInstanceData>();
                if (extra) {
                    entry.instance = extra->data;
                }
            }
            result.push_back(std::move(entry));
        }
        return result;
    }

    static std::uint32_t Drop(Actor& actor, RE::TESBoundObject& item, const DropStack& first,
        const std::vector<std::uint32_t>& indices,
        std::int32_t count, const std::optional<Point>& position, const std::optional<Point>& rotation)
    {
        const RE::BGSObjectInstance object(&item, first.instance.get());
        RE::BSTSmallArray<std::uint32_t, 4> stacks;
        for (const auto index : indices) {
            stacks.push_back(index);
        }
        const auto dropped = actor.DropObject(object, &stacks, count,
            position ? &*position : nullptr, rotation ? &*rotation : nullptr).get();
        return dropped && !dropped->IsDeleted() ? dropped->GetFormID() : 0;
    }

    static void RequireProcess(Actor& actor)
    {
        if (!actor.currentProcess || !actor.currentProcess->middleHigh) {
            throw std::runtime_error("The actor has no active equipment process.");
        }
    }

    static DataValue ReadEquipped(Actor& actor, Index index)
    {
        const auto object = Equipped(actor, index);
        if (object.object == nullptr) {
            return nullptr;
        }
        const auto match = MatchEquipped(actor, object);
        return {{"itemFormId", object.object->GetFormID()}, {"hasInstanceData", object.instanceData != nullptr},
            {"stack", match ? inventory::StackValue(*match) : DataValue(nullptr)}};
    }

    static bool HasWeapon(Actor& actor, Index index)
    {
        const auto object = Equipped(actor, index);
        return object.object && object.object->As<RE::TESObjectWEAP>() != nullptr;
    }

    static Weapon RequireEquipped(Actor& actor, Index index, const inventory::ItemInstance& expected)
    {
        const auto object = Equipped(actor, index);
        auto* base = object.object ? object.object->As<RE::TESObjectWEAP>() : nullptr;
        if (!base || base->GetFormID() != expected.itemFormId) {
            throw std::invalid_argument("The selected weapon is no longer in this slot.");
        }
        const auto match = MatchEquipped(actor, object);
        if (!match || match->stackIndex != expected.stackIndex ||
            inventory::Fingerprint(match->state) != expected.fingerprint) {
            throw std::invalid_argument("The equipped stack changed or is ambiguous.");
        }
        return Weapon(base, object.instanceData.get());
    }

    static bool HandsDrawn(Actor& actor)
    {
        spatial::RequireLoaded3D(actor);
        if (actor.weaponState != RE::WEAPON_STATE::kDrawn && actor.weaponState != RE::WEAPON_STATE::kSheathed) {
            throw std::runtime_error("A draw or sheathe transition is in progress.");
        }
        return actor.GetWeaponMagicDrawn();
    }

    static RE::BSTSmartPointer<RE::BipedAnim> CurrentBiped(Actor& actor)
    {
        spatial::RequireLoaded3D(actor);
        const auto biped = actor.GetCurrentBiped();
        if (!biped || !biped->GetRoot() || biped->GetRequester().get().get() != &actor) {
            throw std::runtime_error("The current biped does not belong to the loaded actor.");
        }
        return biped;
    }

    static RE::BSTSmartPointer<RE::BipedAnim> RequireBiped(Actor& actor, Index index)
    {
        auto* ammo = actor.GetCurrentAmmo(index);
        if (!ammo || ammo->IsDeleted()) {
            throw std::runtime_error("The equipped slot has no current ammunition.");
        }
        return CurrentBiped(actor);
    }

    static void Reparent(Actor& actor, const Weapon& weapon, Index index, bool drawn)
    {
        const auto biped = CurrentBiped(actor);
        actor.DoReparentWeapon(weapon.object->As<RE::TESObjectWEAP>(), index, drawn);
    }
};

static_assert(std::to_underlying(RE::GUN_STATE::kFireSighted) == 8);
static_assert(std::to_underlying(RE::PACKAGE_OBJECT_TYPE::kHeadtrack) == 29);

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.item_actions",
    [](Channel& channel, const std::filesystem::path&) {
        auto routes = std::make_unique<forms::RouteSet>(channel);
        RegisterItemActions<Engine>(*routes, forms::World());
        RegisterLoadout<Engine>(*routes, forms::World());
        ActiveRoutes() = std::move(routes);
    },
    [] {
        ActiveRoutes().reset();
    }
});

}
}
