#include "service.h"
#include "arguments.h"
#include <cmath>
#include <limits>
#include <stdexcept>

namespace f4forge::forms {

namespace {

std::uint64_t Unsigned(const DataValue& arguments, const char* name, std::uint64_t maximum)
{
    return ReadUnsigned(arguments.at(name), name, maximum);
}

std::uint32_t FormId(const DataValue& arguments, const char* name = "formId")
{
    return static_cast<std::uint32_t>(Unsigned(arguments, name, std::numeric_limits<std::uint32_t>::max()));
}

std::uint64_t Generation(const DataValue& arguments, const char* name = "session")
{
    const auto generation = Unsigned(arguments, name, std::numeric_limits<std::uint64_t>::max());
    if (generation == 0) {
        throw std::invalid_argument("A resolved object's nonzero session is required.");
    }
    return generation;
}

}

Session::Session(IsGameThread isGameThread) : isGameThread_(std::move(isGameThread))
{
    if (!isGameThread_) {
        throw std::invalid_argument("An engine game-thread check is required.");
    }
}

void Session::Ready(bool ready)
{
    std::lock_guard lock(gate_);
    if (ready != ready_) {
        ++generation_;
    }
    ready_ = ready;
}

void Session::Reset()
{
    std::lock_guard lock(gate_);
    ++generation_;
}

std::uint64_t Session::Require(std::uint64_t expected) const
{
    std::lock_guard lock(gate_);
    if (!ready_) {
        throw std::runtime_error("Game objects are unavailable until game data is ready and loading has finished.");
    }
    if (!isGameThread_()) {
        throw std::runtime_error("Game object operations must execute in the game thread.");
    }
    if (expected != 0 && expected != generation_) {
        throw std::runtime_error("Game object belongs to an expired game session. Resolve it again.");
    }
    return generation_;
}

Service::Service(Channel& channel, Session& session, Backend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.describe || !backend_.resolve || !backend_.reference) {
        throw std::invalid_argument("A complete game object backend is required.");
    }
    routes_.Add("forms.describe", [this](const DataValue& arguments) {
        const auto generation = session_.Require(arguments.contains("session") ? Generation(arguments) : 0);
        return Describe(backend_.describe(FormId(arguments)), generation);
    });
    routes_.Add("forms.resolve", [this](const DataValue& arguments) {
        const auto generation = session_.Require();
        if (!arguments.contains("editorId")) {
            Unsigned(arguments, "localId", 0xffffff);
        }
        return Describe(backend_.resolve(arguments), generation);
    });
    routes_.Add("forms.reference", [this](const DataValue& arguments) {
        session_.Require(Generation(arguments));
        return backend_.reference(FormId(arguments));
    });
}

DataValue Service::Describe(DataValue value, std::uint64_t generation) const
{
    if (!value.is_null()) {
        value["session"] = generation;
    }
    return value;
}

}
