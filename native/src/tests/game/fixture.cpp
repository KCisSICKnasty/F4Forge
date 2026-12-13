#include "fixture.h"
#include <iostream>

namespace
{
bool onGameThread = true;
}

bool f4forge::threading::IsGameThread()
{
    return onGameThread;
}

namespace fixture
{
void Require(bool condition, const std::string& message)
{
    if (!condition)
    {
        throw std::runtime_error(message);
    }
}

DataValue Fixture::Call(const std::string& name, const DataValue& arguments)
{
    const auto& serializer = channel.Serializer();
    const auto request = serializer.Serialize({{"method", name}, {"arguments", arguments}});
    return serializer.Deserialize(channel.Call(request));
}

DataValue Fixture::Value(const std::string& name, const DataValue& arguments)
{
    const auto response = Call(name, arguments);
    Require(response.at("success") == true, name + " failed: " + response.dump());
    return response.at("value");
}

void Fixture::Reject(const std::string& name, const DataValue& arguments)
{
    const auto response = Call(name, arguments);
    Require(response.at("error").at("code") == "handler_failed", name + " should reject this request.");
}

int Run(void (*check)(Fixture&))
{
    Fixture test;
    f4forge::Components components;
    try
    {
        components.Start(test.channel, {});
        onGameThread = false;
        for (const auto& name : test.channel.RegisteredMethods())
        {
            const auto response = test.Call(name);
            Require(response.at("error").at("message") == "This operation requires the game thread.",
                name + " did not check the game thread first.");
        }
        onGameThread = true;
        check(test);
        components.Stop();
        Require(test.channel.RegisteredMethods().empty(), "Route leaked after component shutdown.");
        return 0;
    }
    catch (const std::exception& error)
    {
        components.Stop();
        std::cerr << error.what() << '\n';
        return 1;
    }
}
}
