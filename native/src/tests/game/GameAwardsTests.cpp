#include "fixture.h"
#include "../../modules/game/awards_routes.h"

namespace
{
using fixture::Require;

struct Awards
{
    static inline Awards* instance = nullptr;
    std::vector<std::string> calls;
    bool earned = false;

    static Awards& GetSingleton()
    {
        if (!instance)
        {
            throw std::runtime_error("Unexpected provider lookup.");
        }
        return *instance;
    }

    bool DoGetUltimateAwardEarned() const
    {
        return earned;
    }

    void DoUnlockAward(std::int32_t id)
    {
        calls.push_back("unlock " + std::to_string(id));
    }

    void DoClearAward(std::int32_t id)
    {
        calls.push_back("clear " + std::to_string(id));
    }

    void DoInitialize()
    {
        calls.push_back("initialize");
    }

    void DoRegister()
    {
        calls.push_back("register");
    }

    void DoDestroy()
    {
        calls.push_back("destroy");
    }
};

const f4forge::ComponentRegistration component(
    f4forge::game::MakeComponent<f4forge::game::awards::Register<Awards>>("game.awards"));

void CheckAwards(fixture::Fixture& test)
{
    Awards provider;
    Awards::instance = &provider;
    const auto query = "game.awards.is_ultimate_earned";
    Require(test.Value(query) == false, "Lost false award status.");
    test.Reject("game.awards.unlock", {{"awardId", -1}});
    test.Reject("game.awards.unlock", {{"awardId", 1.5}});
    test.Reject("game.awards.clear", {{"awardId", UINT64_MAX}});
    test.Reject("game.awards.clear", {{"awardId", 2147483648ULL}});
    test.Reject("game.awards.clear", {{"awardId", true}});
    Require(provider.calls.empty(), "Invalid request invoked an award command.");

    Require(test.Value("game.awards.initialize") == true, "Missing initialization acknowledgement.");
    Require(test.Value("game.awards.register") == true, "Missing registration acknowledgement.");
    Require(test.Value("game.awards.unlock", {{"awardId", INT32_MAX}}) == true, "Missing unlock acknowledgement.");
    Require(test.Value("game.awards.clear", {{"awardId", 0}}) == true, "Missing clear acknowledgement.");
    Require(test.Value("game.awards.destroy") == true, "Missing destruction acknowledgement.");
    const std::vector<std::string> expected{"initialize", "register", "unlock 2147483647", "clear 0", "destroy"};
    Require(provider.calls == expected, "Awards calls were reordered or changed.");

    Awards replacement;
    replacement.earned = true;
    Awards::instance = &replacement;
    Require(test.Value(query) == true, "The route retained an obsolete provider.");
    Awards::instance = nullptr;
}
}

int main()
{
    return fixture::Run(CheckAwards);
}
