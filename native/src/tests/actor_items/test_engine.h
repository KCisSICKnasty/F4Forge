#pragma once

#include "../../modules/actors/loadout_routes.h"
#include <memory>

namespace fixture {

using f4forge::DataValue;
namespace inventory = f4forge::inventory;

struct Form {
    std::uint32_t id;
    bool IsDeleted() const { return false; }
};

struct Point {
    float x;
    float y;
    float z;
};

struct EquipParams {
    std::uint32_t stackID;
    std::uint32_t number;
    bool playEquipSounds;
    bool applyNow;
};

enum class PackageType { None, Activator, Armor };
enum class GunState { Drawn, Relaxed };

struct Actor {
    bool loaded = true;
    bool active = true;
    bool biped = true;
    bool drawn = false;
    bool arrow = false;
    bool reparented = false;
    bool played = false;
    bool pickedUp = false;
    bool reset = false;
    bool enabled = false;
    Form* ammo = nullptr;
    EquipParams unequipped{};
    std::uint32_t count = 0;

    Actor* Get3D() { return loaded ? this : nullptr; }

    bool HasObjects(Form*, PackageType type, int number, std::uint32_t id, PackageType& match)
    {
        const auto initial = match;
        match = PackageType::Armor;
        return initial == PackageType::None && type == PackageType::Armor && number == 2 && id == UINT32_MAX;
    }

    void PlayPickUpSound(Form*, bool pickup, bool use) { played = pickup && !use; }

    void PickUpObject(Form* item, int number, bool sounds)
    {
        pickedUp = item->id == 50 && number == 2 && sounds;
    }

    bool DrinkPotion(Form* item, std::uint32_t stack) { return item->id == 40 && stack == 1; }
    void UnequipObject(Form*, EquipParams params) { unequipped = params; }

    void Reset3D(bool all, std::uint32_t additional, bool queue, std::uint32_t excluded)
    {
        reset = all && additional == 3 && !queue && excluded == 2048;
    }

    Form* GetCurrentAmmo(std::uint32_t index) { return index == 0 ? ammo : nullptr; }

    bool GetCurrentFireLocation(std::uint32_t, Point& point)
    {
        point = {1, 2, -3};
        return ammo != nullptr;
    }

    void DrawWeaponMagicHands(bool draw) { drawn = draw; }
    void SetGunState(GunState state, bool value) { enabled = state == GunState::Relaxed && value; }
    void SetCurrentAmmo(std::uint32_t, Form* item) { ammo = item; }
    void SetCurrentAmmoCount(std::uint32_t, std::uint32_t amount) { count = amount; }
    bool ReloadWeapon(const Form&, std::uint32_t) { return false; }
    std::uint32_t UseAmmo(const Form&, std::uint32_t, std::uint32_t shots) { return shots; }
    void AttachArrow(bool, std::uint32_t) { arrow = true; }
    void DetachArrow(bool, std::uint32_t) { arrow = false; }
};

struct Engine {
    using Actor = fixture::Actor;
    using Point = fixture::Point;
    using EquipParams = fixture::EquipParams;
    using PackageType = fixture::PackageType;
    using GunState = fixture::GunState;
    using Index = std::uint32_t;

    static inline Actor player;
    static inline Form item{40};
    static inline Form ammo{41};
    static inline int drops = 0;

    static Actor* RequireActor(std::uint32_t id)
    {
        if (id != 20) {
            throw std::invalid_argument("Invalid actor.");
        }
        return &player;
    }

    static Form* RequireItem(std::uint32_t id)
    {
        if (id != item.id) {
            throw std::invalid_argument("Invalid item.");
        }
        return &item;
    }

    static Form* RequirePotion(std::uint32_t id) { return RequireItem(id); }
    static Form* RequireObject(std::uint32_t id) { return RequireItem(id); }

    static Form* RequireAmmo(std::uint32_t id)
    {
        if (id != ammo.id) {
            throw std::invalid_argument("Invalid ammo.");
        }
        return &ammo;
    }

    static std::shared_ptr<Form> RequirePickup(std::uint32_t id, int count)
    {
        if (id != 50 || count > 2) {
            throw std::invalid_argument("Invalid world stack.");
        }
        return std::make_shared<Form>(id);
    }

    static inventory::StackState State(std::uint32_t index)
    {
        return {2, index == 0, {{80 + index, 0, 1, false}}};
    }

    static inventory::StackState RequireStack(Actor&, Form&, const inventory::ItemInstance& instance)
    {
        const auto state = State(instance.stackIndex);
        if (instance.stackIndex > 1 || inventory::Fingerprint(state) != instance.fingerprint) {
            throw std::invalid_argument("Stale stack.");
        }
        return state;
    }

    struct DropStack {
        inventory::StackState state;
        int instance;
    };

    static std::vector<DropStack> DropStacks(Actor&, Form&)
    {
        return {{State(0), 1}, {State(1), 1}, {State(2), 2}};
    }

    static std::uint32_t Drop(Actor&, Form&, const DropStack&, const std::vector<std::uint32_t>& indices, int count,
        const std::optional<Point>& position, const std::optional<Point>& rotation)
    {
        ++drops;
        if (position && rotation && position->x == -1 && rotation->z == 3 &&
            indices == std::vector<std::uint32_t>{1, 0} && count == 3) {
            return 50;
        }
        return 0;
    }

    static void RequireProcess(Actor& actor)
    {
        if (!actor.active) {
            throw std::runtime_error("Inactive process.");
        }
    }

    static DataValue Describe(Form* form) { return {{"formId", form->id}}; }
    static bool HasWeapon(Actor&, Index index) { return index == 0; }

    static DataValue ReadEquipped(Actor& actor, Index index)
    {
        if (!HasWeapon(actor, index)) {
            return nullptr;
        }
        return {{"itemFormId", item.id}, {"hasInstanceData", true}, {"stack", nullptr}};
    }

    static Form RequireEquipped(Actor& actor, Index index, const inventory::ItemInstance& instance)
    {
        if (!HasWeapon(actor, index) || !RequireStack(actor, *RequireItem(instance.itemFormId), instance).equipped) {
            throw std::invalid_argument("The slot changed.");
        }
        return item;
    }

    static bool HandsDrawn(Actor& actor)
    {
        f4forge::actors::spatial::RequireLoaded3D(actor);
        return actor.drawn;
    }

    static bool RequireBiped(Actor& actor, Index)
    {
        if (!actor.biped) {
            throw std::runtime_error("Missing biped.");
        }
        return true;
    }

    static void Reparent(Actor& actor, const Form&, Index index, bool)
    {
        actor.reparented = RequireBiped(actor, index);
    }
};

}
