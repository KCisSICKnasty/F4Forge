#include "fixture.h"
#include "../../modules/forms/draft_record.h"

namespace {

using fixture::Require;

struct Form {
    unsigned id = 0;
    bool deleted = false;
    bool temporary = false;
    unsigned rollbacks = 0;

    unsigned GetFormID() const { return id; }
    void SetFormID(unsigned value, bool) { id = value; }
    bool GetDelete() const { return deleted; }
    void SetDelete(bool value) { deleted = value; }
    void SetTemporary() { temporary = true; }
};

struct Handler {
    bool accept = false;
    bool IsFormIDInuse(unsigned id) const { return id == 1; }
    bool AddFormToDataHandler(Form*) const { return accept; }
};

using Draft = f4forge::forms::DraftRecord<Form, Handler>;

void Rollback(Form* form) noexcept
{
    ++form->rollbacks;
}

void CheckFactory(fixture::Fixture&)
{
    Handler data;
    Form rejected;
    {
        Draft draft(Rollback, [&] { return &rejected; });
        try {
            draft.AssignId(data, 1, false);
            throw std::runtime_error("Duplicate ID accepted.");
        } catch (const std::invalid_argument&) {
            Require(rejected.id == 0, "Invalid ID changed the draft.");
        }
        draft.AssignId(data, 2, false);
        draft.MarkDeleted(true);
        try {
            draft.Register(data);
            throw std::runtime_error("Deleted draft submitted.");
        } catch (const std::logic_error&) {
            draft.MarkDeleted(false);
        }
        Require(!draft.Register(data), "Registration failure lost.");
    }
    Require(rejected.rollbacks == 1, "Failed registration did not roll back exactly once.");

    Form accepted;
    data.accept = true;
    {
        Draft draft(Rollback, [&] { return &accepted; });
        draft.AssignId(data, 3, false);
        draft.MakeTemporary();
        Require(draft.Register(data), "Registration failed.");
        try {
            draft.Register(data);
            throw std::runtime_error("Registered a draft twice.");
        } catch (const std::logic_error&) {
            Require(accepted.temporary, "Temporary marker was lost.");
        }
    }
    Require(accepted.rollbacks == 0, "Successful registration rolled back.");
}

}

int main()
{
    return fixture::Run(CheckFactory);
}
