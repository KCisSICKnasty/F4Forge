#pragma once

#include "../inventory/item_instance.h"
#include "spatial_routes.h"
#include <optional>
#include <unordered_set>
#include <utility>

namespace f4forge::actors::items {

inline std::uint32_t Unsigned(const DataValue& input, const char* name, std::uint32_t maximum = UINT32_MAX)
{
    return static_cast<std::uint32_t>(forms::ReadUnsigned(input.at(name), name, maximum));
}

inline std::uint32_t RelatedId(const DataValue& input, const char* id, const char* session)
{
    if (forms::RequiredSession(input, session) != forms::RequiredSession(input, "session")) {
        throw std::invalid_argument("Related forms must belong to the actor's session.");
    }
    return forms::RequiredFormId(input, id);
}

template<class Point>
std::optional<Point> OptionalPoint(const DataValue& input, const char* key)
{
    const auto& value = input.at(key);
    if (value.is_null()) {
        return std::nullopt;
    }
    return spatial::ReadPoint<Point>(value);
}

template<class Engine>
DataValue Drop(typename Engine::Actor& actor, const DataValue& input)
{
    const auto& selected = input.at("items");
    if (!selected.is_array() || selected.empty()) {
        throw std::invalid_argument("Select at least one stack.");
    }
    const auto count = inventory::ReadCount(input);
    const auto position = OptionalPoint<typename Engine::Point>(input, "position");
    const auto rotation = OptionalPoint<typename Engine::Point>(input, "rotation");
    const auto itemId = forms::RequiredFormId(selected.front(), "itemFormId");
    auto* item = Engine::RequireItem(itemId);
    const auto stacks = Engine::DropStacks(actor, *item);
    if (selected.size() > stacks.size()) {
        throw std::invalid_argument("The selection exceeds the available stacks.");
    }
    std::unordered_set<std::uint32_t> seen;
    std::vector<std::uint32_t> indices;
    std::uint64_t available = 0;
    for (const auto& row : selected) {
        const auto instance = inventory::ReadItemInstance(row);
        if (instance.itemFormId != itemId || !seen.insert(instance.stackIndex).second) {
            throw std::invalid_argument("Select distinct stacks of one base item.");
        }
        if (instance.stackIndex >= stacks.size()) {
            throw std::invalid_argument("The selected stack no longer exists.");
        }
        const auto& stack = stacks[instance.stackIndex];
        if (stack.state.count == 0 || inventory::Fingerprint(stack.state) != instance.fingerprint) {
            throw std::runtime_error("The inventory item changed. Read the inventory again.");
        }
        // DropObject uses one instance for the entire array of stack indices.
        if (!indices.empty() && stack.instance != stacks[indices.front()].instance) {
            throw std::invalid_argument("Cannot combine different item instances in one drop.");
        }
        available += stack.state.count;
        indices.push_back(instance.stackIndex);
    }
    if (static_cast<std::uint64_t>(count) > available) {
        throw std::invalid_argument("The drop count exceeds the selected stacks.");
    }
    const auto& first = stacks[indices.front()];
    const auto id = Engine::Drop(actor, *item, first, indices, count, position, rotation);
    return id == 0 ? DataValue(nullptr) : DataValue(id);
}

template<class Engine>
void RegisterItemActions(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    using PackageType = typename Engine::PackageType;
    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& input) -> DataValue {
            session.Require(forms::RequiredSession(input, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(input, "formId"));
            return handler(*actor, input);
        });
    };
    add("actors.has_objects", [](Actor& actor, const DataValue& input) {
        auto* item = Engine::RequireObject(RelatedId(input, "itemFormId", "itemSession"));
        const auto type = static_cast<PackageType>(Unsigned(input, "objectType", 29));
        auto match = static_cast<PackageType>(Unsigned(input, "matchType", 29));
        const auto found = actor.HasObjects(item, type, inventory::ReadCount(input), Unsigned(input, "id"), match);
        return DataValue{{"found", found}, {"matchType", std::to_underlying(match)}};
    });
    add("actors.play_pick_up_sound", [](Actor& actor, const DataValue& input) {
        auto* item = Engine::RequireItem(RelatedId(input, "itemFormId", "itemSession"));
        actor.PlayPickUpSound(item, spatial::ReadBoolean(input, "pickUp"), spatial::ReadBoolean(input, "use"));
        return true;
    });
    add("actors.pick_up_object", [](Actor& actor, const DataValue& input) {
        const auto count = inventory::ReadCount(input);
        const auto target = Engine::RequirePickup(RelatedId(input, "targetFormId", "targetSession"), count);
        actor.PickUpObject(target.get(), count, spatial::ReadBoolean(input, "playSounds"));
        return true;
    });
    add("actors.drink_potion", [](Actor& actor, const DataValue& input) {
        const auto instance = inventory::ReadItemInstance(input);
        auto* potion = Engine::RequirePotion(instance.itemFormId);
        Engine::RequireStack(actor, *potion, instance);
        return actor.DrinkPotion(potion, instance.stackIndex);
    });
    add("actors.unequip_object", [](Actor& actor, const DataValue& input) {
        const auto instance = inventory::ReadItemInstance(input);
        auto* item = Engine::RequireItem(instance.itemFormId);
        const auto state = Engine::RequireStack(actor, *item, instance);
        if (!state.equipped) {
            throw std::invalid_argument("The selected stack is not equipped.");
        }
        typename Engine::EquipParams params{};
        params.stackID = instance.stackIndex;
        params.number = state.count;
        params.playEquipSounds = spatial::ReadBoolean(input, "playSounds");
        params.applyNow = true;
        actor.UnequipObject(item, params);
        return true;
    });
    add("actors.drop_items", Drop<Engine>);
    add("actors.reset_3d_with_options", [](Actor& actor, const DataValue& input) {
        constexpr std::uint32_t knownFlags = (1u << 12) - 1;
        const auto additional = Unsigned(input, "additionalFlags", knownFlags);
        const auto exclude = Unsigned(input, "excludeFlags", knownFlags);
        const auto queue = spatial::ReadBoolean(input, "queueReset");
        if (!queue) {
            spatial::RequireLoaded3D(actor);
        }
        actor.Reset3D(spatial::ReadBoolean(input, "reloadAll"), additional, queue, exclude);
        return true;
    });
}

}
