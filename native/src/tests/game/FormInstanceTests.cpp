#include "fixture.h"
#include "../../modules/forms/object_retention.h"

namespace {

using fixture::Require;

struct Object {
    int count = 0;
    int base = 10;
    int clone = 0;
    bool available = true;
    bool alias = false;

    void IncRef() { ++count; }
    void DecRef() { --count; }
    const int* GetBaseInstanceData() const { return available ? &base : nullptr; }

    int* CreateInstanceData(const int* value)
    {
        Require(count == 1, "Creation without a retained owner.");
        clone = *value;
        return alias ? &base : &clone;
    }
};

void CheckRetention(fixture::Fixture&)
{
    Object object;
    const auto copied = f4forge::forms::VisitNewInstance(object, [&](int* instance) {
        Require(object.count == 1, "The owner was released before the visit.");
        *instance = 11;
    });
    Require(copied && object.base == 10 && object.clone == 11 && object.count == 0, "Copy lifetime failed.");

    try {
        f4forge::forms::VisitNewInstance(object, [](int*) { throw std::invalid_argument("Visitor error"); });
        throw std::runtime_error("Visitor failure was lost.");
    } catch (const std::invalid_argument&) {
        Require(object.count == 0, "Exception leaked a reference.");
    }
    object.available = false;
    Require(!f4forge::forms::VisitNewInstance(object, [](int*) {}), "Created without base data.");
    Require(object.count == 0, "Early return leaked a reference.");

    object.available = true;
    object.alias = true;
    bool visited = false;
    bool rejected = false;
    try {
        f4forge::forms::VisitNewInstance(object, [&](int*) { visited = true; });
    } catch (const std::runtime_error&) {
        rejected = true;
    }
    Require(rejected && !visited && object.count == 0, "Borrowed instance was treated as owned.");
}

}

int main()
{
    return fixture::Run(CheckRetention);
}
