#pragma once

#include "../../modules/game/routes.h"

namespace fixture
{
using f4forge::DataValue;

void Require(bool condition, const std::string& message);

struct Fixture
{
    f4forge::Channel channel;

    DataValue Call(const std::string& name, const DataValue& arguments = nullptr);
    DataValue Value(const std::string& name, const DataValue& arguments = nullptr);
    void Reject(const std::string& name, const DataValue& arguments = nullptr);
};

int Run(void (*check)(Fixture&));
}
