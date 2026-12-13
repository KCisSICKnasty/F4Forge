#include "fixture.h"
#include "../../modules/forms/component_access.h"

namespace {

using fixture::Require;

struct Record {
    int type = 1;
    std::string calls;
    Record* owner = nullptr;

    int GetFormType() const { return type; }
    int GetFormComponentType() const { return 0; }
    void InitializeData() { calls += 'I'; }
    void InitItemImpl() { calls += 'F'; }
    void ClearData() { calls += 'X'; }
    void Copy(Record*) { calls += 'C'; }
    void InitializeDataComponent() { calls += 'i'; }
    void InitComponent() { calls += 'f'; }
    void ClearDataComponent() { calls += 'x'; }
    void CopyComponent(Record*) { calls += 'c'; }
    void CopyComponent(Record*, Record* newOwner)
    {
        owner = newOwner;
        calls += 'o';
    }
};

using Lifecycle = f4forge::forms::RecordLifecycle<Record>;
using Component = f4forge::forms::ComponentAccess<Record, Record, Record>;

void CheckLifecycle(fixture::Fixture&)
{
    Record source;
    Record destination;
    Lifecycle::Initialize(destination);
    Component::Initialize(destination);
    Lifecycle::Copy(destination, source);
    Component::Copy(destination, source);
    Component::CopyForOwner(destination, source, destination);
    Require(destination.owner == &destination, "Owner was not forwarded.");
    Component::Finish(destination);
    Lifecycle::Finish(destination);
    Component::Clear(destination);
    Lifecycle::Clear(destination);
    Require(destination.calls == "IiCcofFxX" && source.calls.empty(), "Incorrect lifecycle order.");
    try {
        Component::Copy(source, source);
        throw std::runtime_error("Self-copy accepted.");
    } catch (const std::invalid_argument&) {
        Require(source.calls.empty(), "Self-copy changed source.");
    }
    destination.type = 2;
    try {
        Lifecycle::Copy(source, destination);
        throw std::runtime_error("Mismatched records accepted.");
    } catch (const std::invalid_argument&) {
        Require(source.calls.empty(), "Invalid copy changed destination.");
    }
}

}

int main()
{
    return fixture::Run(CheckLifecycle);
}
