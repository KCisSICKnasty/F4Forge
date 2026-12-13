#include "command_routes.h"
#include "engine.h"
#include <RE/T/TaskQueueInterface.h>

namespace f4forge::player
{
namespace
{
struct CommandEngine : Engine
{
    using Queue = RE::TaskQueueInterface;

    template<class Target>
    static RE::NiPointer<Target> Loaded(std::uint32_t id)
    {
        RE::NiPointer<Target> target(RE::TESForm::GetFormByID<Target>(id));
        if (!target || target->IsDeleted() || !target->Get3D())
        {
            throw std::invalid_argument("A live reference with loaded 3D is required.");
        }
        return target;
    }

    static RE::NiPointer<RE::Actor> RequireActor(std::uint32_t id)
    {
        return Loaded<RE::Actor>(id);
    }

    static RE::NiPointer<RE::NiNode> RequireRoot(std::uint32_t id)
    {
        const auto target = Loaded<RE::TESObjectREFR>(id);
        RE::NiPointer<RE::NiNode> root(target->Get3D()->IsNode());
        if (!root)
        {
            throw std::invalid_argument("The reference's 3D root must be a node.");
        }
        return root;
    }

    static RE::NiPointer<RE::TESObjectREFR> RequireFurniture(std::uint32_t id)
    {
        auto target = Loaded<RE::TESObjectREFR>(id);
        auto* base = target->GetObjectReference();
        if (!base || base->IsDeleted() || !base->As<RE::TESFurniture>())
        {
            throw std::invalid_argument("The reference must be furniture.");
        }
        return target;
    }
};

const ComponentRegistration commands(game::MakeComponent<RegisterCommands<CommandEngine>>("player.commands"));
}
}
