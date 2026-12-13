#include "../../modules/actors/state_routes.h"
#include <iostream>
#include <limits>
#include <thread>

namespace {

using f4forge::Channel;
using f4forge::DataValue;

void Require(bool condition, const std::string& message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

enum class Sex : std::uint32_t { kMale, kFemale, kTotal, kNone = 0xFFFFFFFF };

struct TestActor {
    std::string_view enabledFlag;
    Sex sex = Sex::kFemale;
    float desiredSpeed = 12.5f;
    const void* currentProcess = this;

    std::int16_t GetLevel() const { return -12; }
    Sex GetSex() const { return sex; }
    std::uint32_t GetNPC() const { return 7; }
    std::uint8_t GetMobilityCrippled() const { return 255; }
    float GetDesiredSpeed() const { return desiredSpeed; }
    float GetAcrobatics() const { return 1.25f; }

    bool GetGhost() const { return enabledFlag == "GetGhost"; }
    bool IsVisible() const { return enabledFlag == "IsVisible"; }
    bool IsSneaking() const { return enabledFlag == "IsSneaking"; }
    bool IsJumping() const { return enabledFlag == "IsJumping"; }
    bool IsInCombat() const { return enabledFlag == "IsInCombat"; }
    bool HasBeenAttacked() const { return enabledFlag == "HasBeenAttacked"; }
    bool IsFollowing() const { return enabledFlag == "IsFollowing"; }
    bool IsCrippled() const { return enabledFlag == "IsCrippled"; }
    bool IsQuadruped() const { return enabledFlag == "IsQuadruped"; }
    bool GetCannibal() const { return enabledFlag == "GetCannibal"; }
    bool GetVampireFeed() const { return enabledFlag == "GetVampireFeed"; }
    bool CalculateCachedOwnerIsNPC() const { return enabledFlag == "CalculateCachedOwnerIsNPC"; }
    bool CalculateCachedOwnerIsUndead() const { return enabledFlag == "CalculateCachedOwnerIsUndead"; }
    bool CalculateCachedOwnerIsInCombatantFaction() const { return enabledFlag == "CalculateCachedOwnerIsInCombatantFaction"; }
    bool GetAnimationCanBeInterpolated() const { return enabledFlag == "GetAnimationCanBeInterpolated"; }
    bool ShouldDoCharacterUpdate() const { return enabledFlag == "ShouldDoCharacterUpdate"; }
    bool ShouldPivotToFaceCamera() const { return enabledFlag == "ShouldPivotToFaceCamera"; }
    bool ShouldHandleEquipNow() const { return enabledFlag == "ShouldHandleEquipNow"; }
    bool IsPowerAttackCoolingDown() const { return enabledFlag == "IsPowerAttackCoolingDown"; }
    bool IsPathValid() const { return enabledFlag == "IsPathValid"; }
    bool IsPathing() const { return enabledFlag == "IsPathing"; }
    bool IsPathingComplete() const { return enabledFlag == "IsPathingComplete"; }
};

class Fixture {
public:
    Fixture()
    {
        session.Ready(true);
        arguments = {{"formId", 20}, {"session", session.Require()}};
    }

    void Register(f4forge::forms::RouteSet& routes)
    {
        f4forge::actors::RegisterStateRoutes<TestActor>(routes, session, [this](std::uint32_t id) {
            ++lookups;
            return id == 20 ? &actor : nullptr;
        }, [](std::uint32_t id) {
            return DataValue{{"formId", id}, {"type", "NPC_"}};
        });
    }

    DataValue Call(const std::string& method, const DataValue& input)
    {
        const auto& serializer = channel.Serializer();
        const auto request = serializer.Serialize({{"method", method}, {"arguments", input}});
        return serializer.Deserialize(channel.Call(request));
    }

    DataValue Read(const std::string& method)
    {
        const auto response = Call(method, arguments);
        Require(response.at("success").get<bool>(), method + " failed.");
        return response.at("value");
    }

    void CheckFlag(const std::string& method, std::string_view flag)
    {
        actor.enabledFlag = flag;
        Require(Read(method) == true, method + " read the wrong flag.");
        actor.enabledFlag = {};
        Require(Read(method) == false, method + " lost a false result.");
    }

    void CheckResults()
    {
        Require(Read("actors.get_level") == -12, "Level lost its sign.");
        Require(Read("actors.get_mobility_crippled") == 255, "Mobility lost its byte value.");
        Require(Read("actors.get_desired_speed") == 12.5, "Incorrect desired speed.");
        Require(Read("actors.get_acrobatics") == 1.25, "Incorrect acrobatics.");
        const auto npc = Read("actors.get_npc");
        Require(npc.at("formId") == 7 && npc.at("session") == session.Require(), "Wrong base NPC or session.");
        Require(Read("actors.get_sex") == 1, "Expected female.");
        actor.sex = Sex::kMale;
        Require(Read("actors.get_sex") == 0, "Expected male.");
        actor.sex = Sex::kNone;
        Require(Read("actors.get_sex") == 0xFFFFFFFFu, "Unspecified sex lost its sentinel.");

        CheckFlag("actors.is_ghost", "GetGhost");
        CheckFlag("actors.is_visible", "IsVisible");
        CheckFlag("actors.is_sneaking", "IsSneaking");
        CheckFlag("actors.is_jumping", "IsJumping");
        CheckFlag("actors.is_in_combat", "IsInCombat");
        CheckFlag("actors.has_been_attacked", "HasBeenAttacked");
        CheckFlag("actors.is_following", "IsFollowing");
        CheckFlag("actors.is_crippled", "IsCrippled");
        CheckFlag("actors.is_quadruped", "IsQuadruped");
        CheckFlag("actors.get_cannibal", "GetCannibal");
        CheckFlag("actors.get_vampire_feed", "GetVampireFeed");
        CheckFlag("actors.cached_owner_is_npc", "CalculateCachedOwnerIsNPC");
        CheckFlag("actors.cached_owner_is_undead", "CalculateCachedOwnerIsUndead");
        CheckFlag("actors.cached_owner_is_in_combatant_faction", "CalculateCachedOwnerIsInCombatantFaction");
        CheckFlag("actors.can_interpolate_animation", "GetAnimationCanBeInterpolated");
        CheckFlag("actors.should_do_character_update", "ShouldDoCharacterUpdate");
        CheckFlag("actors.should_pivot_to_face_camera", "ShouldPivotToFaceCamera");
        CheckFlag("actors.should_handle_equip_now", "ShouldHandleEquipNow");
        CheckFlag("actors.is_power_attack_cooling_down", "IsPowerAttackCoolingDown");
        CheckFlag("actors.is_path_valid", "IsPathValid");
        CheckFlag("actors.is_pathing", "IsPathing");
        CheckFlag("actors.is_pathing_complete", "IsPathingComplete");
    }

    void CheckRejections()
    {
        const auto generation = session.Require();
        const auto before = lookups;
        for (const auto& invalid : {DataValue(nullptr), DataValue{{"formId", 20}},
                 DataValue{{"formId", 0}, {"session", generation}},
                 DataValue{{"formId", 0x100000000ULL}, {"session", generation}},
                 DataValue{{"formId", 20}, {"session", 0}},
                 DataValue{{"formId", 20}, {"session", -1}}}) {
            Require(Call("actors.get_level", invalid).at("success") == false, "Invalid identity accepted.");
        }

        DataValue response;
        std::thread worker([&] { response = Call("actors.get_level", arguments); });
        worker.join();
        Require(response.at("success") == false, "Off-thread call accepted.");
        Require(lookups == before, "Invalid input reached the engine.");

        const DataValue missing{{"formId", 21}, {"session", generation}};
        Require(Call("actors.get_level", missing).at("success") == false, "Missing actor accepted.");
        actor.sex = Sex::kTotal;
        Require(Call("actors.get_sex", arguments).at("success") == false, "Invalid sex accepted.");
        actor.desiredSpeed = std::numeric_limits<float>::infinity();
        Require(Call("actors.get_desired_speed", arguments).at("success") == false, "Infinite speed accepted.");
        actor.currentProcess = nullptr;
        Require(Call("actors.is_pathing", arguments).at("success") == false, "Missing AI process accepted.");
        Require(Read("actors.get_level") == -12, "An identity query unexpectedly required AI.");

        const auto beforeReset = lookups;
        session.Ready(false);
        Require(Call("actors.get_npc", arguments).at("success") == false, "Unavailable world accepted.");
        session.Reset();
        session.Ready(true);
        Require(Call("actors.get_npc", arguments).at("success") == false, "Stale actor accepted.");
        Require(lookups == beforeReset, "A stale actor reached the engine.");
    }

    Channel channel;

private:
    f4forge::forms::Session session{[owner = std::this_thread::get_id()] {
        return owner == std::this_thread::get_id();
    }};
    TestActor actor;
    DataValue arguments;
    int lookups = 0;
};

}

int main()
{
    try {
        Fixture fixture;
        {
            f4forge::forms::RouteSet routes(fixture.channel);
            fixture.Register(routes);
            Require(fixture.channel.RegisteredMethods().size() == 28, "Incomplete actor state routes.");
            fixture.CheckResults();
            fixture.CheckRejections();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Actor state routes survived shutdown.");
        std::cout << "Actor state routes, sessions, thread checks and cleanup passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
