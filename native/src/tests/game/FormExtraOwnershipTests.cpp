#include "fixture.h"
#include "../../modules/forms/extra_ownership.h"

namespace {

using fixture::Require;

enum class Type { kNone, Health, Other, Missing, kTotal };

struct Node {
    static constexpr auto TYPE = Type::Health;
    Type type = TYPE;
    Node* next = nullptr;

    Type GetExtraType() const { return type; }
};

struct List {
    std::unique_ptr<Node> first;
    Node last{Type::Other};

    Node* GetByType(Type type) const
    {
        if (first && first->type == type) {
            return first.get();
        }
        return nullptr;
    }

    bool HasType(Type type) const { return GetByType(type) != nullptr; }

    void AddExtra(Node* node)
    {
        first.reset(node);
        first->next = &last;
    }

    std::unique_ptr<Node> RemoveExtra(Type type)
    {
        if (!HasType(type)) {
            return nullptr;
        }
        return std::move(first);
    }

    template<class Extra>
    std::unique_ptr<Extra> RemoveExtra()
    {
        return RemoveExtra(Extra::TYPE);
    }
};

void CheckOwnership(fixture::Fixture&)
{
    List list;
    auto item = std::make_unique<Node>();
    f4forge::forms::InsertExtra(list, item);
    Require(!item && list.first, "Insertion did not transfer ownership.");
    auto duplicate = std::make_unique<Node>();
    try {
        f4forge::forms::InsertExtra(list, duplicate);
        throw std::runtime_error("Duplicate accepted.");
    } catch (const std::invalid_argument&) {
        Require(duplicate != nullptr, "Rejected insertion consumed the entry.");
    }
    Require(!f4forge::forms::ExtractExtra(list, Type::Missing), "Missing entry reported present.");
    auto removed = f4forge::forms::ExtractTypedExtra<Node>(list);
    Require(removed && !removed->next && !list.first, "Removal retained a borrowed link.");
    f4forge::forms::InsertExtra(list, removed);
    list.first->next = nullptr;
    try {
        auto tail = f4forge::forms::ExtractExtra(list, Type::Health);
        throw std::runtime_error("Tail removal accepted.");
    } catch (const std::logic_error&) {
        Require(list.first != nullptr, "Tail guard mutated the list.");
    }
}

}

int main()
{
    return fixture::Run(CheckOwnership);
}
