#pragma once

#include "../../modules/actors/dialogue_routes.h"
#include <memory>

namespace fixture {

struct Form {
    bool created = false;
    bool IsDeleted() const { return false; }
    bool IsCreated() const { return created; }
};

struct Sound {
    bool valid = false;
    bool envelope = false;
    static inline bool stopped = false;

    bool IsValid() const { return valid; }
    bool IsPlaying() const { return valid; }
    bool IsEnvelopeLoop() const { return envelope; }
    void Stop() { stopped = true; }
};

struct Actor {
    bool active = true;
    bool dead = false;
    bool speakingDone = false;
    bool dialogue = false;
    bool playerPartner = false;
    bool interrupt = false;
    bool seated = false;
    bool interacting = false;
    bool fled = false;
    bool assigned = false;
    bool consumed = false;
    bool fed = false;
    bool hasMount = false;
    float voiceTimer = 1;
    Form* keyword = nullptr;
    Form* cell = nullptr;
    std::string response = "R\xC3\xA9ponse";

    const std::string& GetResponseString() const { return response; }
    Form* GetSpeakingAnimArchType() const { return keyword; }
    bool QSpeakingDone() const { return speakingDone; }
    void SetSpeakingDone(bool done) { speakingDone = done; }
    void SetInDialoguewithPlayer(bool value) { playerPartner = value; }
    void EndDialogue() { dialogue = false; }

    bool InitiateDialogue(Actor*, Form* first, Form* second)
    {
        dialogue = first != nullptr && second == nullptr;
        return dialogue;
    }

    void UpdateVoiceTimer(bool force) { voiceTimer -= force ? 0.5f : 0.25f; }
    void EndInterruptPackage(bool skipDialogue) { interrupt = !skipDialogue; }
    void InitiateDoNothingPackage() { interrupt = true; }
    void InitiateGetUpPackage() { seated = false; }
    Form* GetParentCell() const { return cell; }

    void InitiateFlee(Actor* source, bool once, bool knows, bool combat, Form* destinationCell,
        Actor* destination, float from, float to)
    {
        fled = source && once && !knows && combat && destination && destinationCell && from == 1 && to == 2;
    }

    void PutCreatedPackage(Form*, bool temporary, bool created, bool allow)
    {
        assigned = temporary && !created && allow;
    }

    bool PutActorInChairBedQuick(Actor* furniture, std::uint32_t marker)
    {
        seated = furniture && marker == 1;
        return seated;
    }

    void StopInteractingQuick(bool instance, bool move, bool update)
    {
        interacting = !(instance && !move && update);
    }

    bool PerformAction(Form*, Actor* target) { return target == nullptr; }

    void PlaySoundByEditorName(Sound& handle, const char* name, bool loop, std::uint32_t flags)
    {
        handle.valid = !loop && flags == UINT32_MAX;
        handle.envelope = std::string_view(name) == "Loop";
    }

    Actor* Get3D() { return active ? this : nullptr; }
    bool IsDead(bool) const { return dead; }
    void SetCannibal(bool) {}
    void SetVampireFeed(bool) {}
    bool GetCannibal() const { return false; }
    bool GetVampireFeed() const { return false; }
    void InitiateCannibalPackage(Actor* target) { consumed = target->dead; }
    void InitiateVampireFeedPackage(Actor* target, Actor* furniture) { fed = target && furniture; }
};

struct Engine {
    using Actor = fixture::Actor;
    using SoundHandle = Sound;
    using Id = std::optional<std::uint32_t>;
    static inline auto npc = std::make_shared<Actor>();
    static inline auto target = std::make_shared<Actor>();
    static inline auto furniture = std::make_shared<Actor>();
    static inline Form package;
    static inline Form cell;
    static inline Form action;

    static void Check(bool condition)
    {
        if (!condition) {
            throw std::invalid_argument("Invalid fixture state.");
        }
    }

    static std::shared_ptr<Actor> RequireActor(std::uint32_t id)
    {
        Check(id == 20 || id == 21);
        return id == 20 ? npc : target;
    }

    static void RequireActive(Actor& actor) { Check(actor.active && !actor.dead); }
    static void RequireDialogue(Actor& actor) { Check(actor.dialogue); }
    static void RequirePlayerPartner(Actor& actor) { Check(actor.dialogue); }
    static void RequireNpcDialogue(Actor& actor) { Check(actor.dialogue); }
    static void RequireInterrupt(Actor& actor) { Check(actor.interrupt); }
    static void RequireFree(Actor& actor) { Check(!actor.seated); }
    static void RequireInteraction(Actor& actor) { Check(actor.interacting); }
    static void RequireSeatedOrSleeping(Actor& actor) { Check(actor.seated); }
    static bool PlaceOnMount(Actor& actor) { return actor.hasMount; }

    static void RequireDialogueStart(Actor& actor, Actor& partner)
    {
        RequireActive(partner);
        Check(!actor.dialogue);
    }

    static void RequireFeedTarget(Actor&, Actor* occupied)
    {
        Check(occupied == nullptr || occupied == furniture.get());
    }

    static f4forge::DataValue Describe(Form*) { return {{"type", "KYWD"}}; }

    static Form* RequirePackage(std::uint32_t id)
    {
        Check(id == 30);
        return &package;
    }

    static Form* RequireAction(std::uint32_t id)
    {
        Check(id == 31);
        return &action;
    }

    static Form* Location(Id id)
    {
        return id ? RequirePackage(*id) : nullptr;
    }

    static Form* Cell(Id id)
    {
        Check(!id || *id == 32);
        return id ? &cell : nullptr;
    }

    static std::shared_ptr<Actor> Reference(Id id)
    {
        return id ? RequireActor(*id) : nullptr;
    }

    static std::shared_ptr<Actor> Furniture(Id id, std::optional<std::uint32_t> index)
    {
        Check(!id || *id == 33);
        Check(!index || *index < 2);
        return id ? furniture : nullptr;
    }
};

}
