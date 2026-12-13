#pragma once

#include "engine_access.h"
#include <cstdint>
#include <memory>

namespace f4forge::forms {

// Creation contexts differ in how they undo an allocation and any provisional
// registry entries. Require their matching rollback function before allocation.
template<class Form, class Handler>
class DraftRecord final {
public:
    using Rollback = void (*)(Form*) noexcept;

    template<class Allocate>
    explicit DraftRecord(Rollback rollback, Allocate allocate) : form_(nullptr, rollback)
    {
        RequireEngineThread();
        if (rollback == nullptr) {
            throw std::invalid_argument("A draft rollback function is required.");
        }
        form_.reset(allocate());
        if (!form_) {
            throw std::runtime_error("The engine did not create a form.");
        }
    }

    DraftRecord(const DraftRecord&) = delete;
    DraftRecord& operator=(const DraftRecord&) = delete;

    Form& Get() const
    {
        RequireEngineThread();
        if (!form_) {
            throw std::logic_error("The form has already been registered.");
        }
        return *form_;
    }

    void AssignId(Handler& data, std::uint32_t id, bool updateFile)
    {
        auto& form = Get();
        if (id == 0 || data.IsFormIDInuse(id)) {
            throw std::invalid_argument("The proposed form ID is unavailable.");
        }
        form.SetFormID(id, updateFile);
        if (form.GetFormID() != id) {
            throw std::runtime_error("The engine did not accept the proposed form ID.");
        }
    }

    void MakeTemporary()
    {
        Get().SetTemporary();
    }

    void MarkDeleted(bool deleted)
    {
        Get().SetDelete(deleted);
    }

    bool Register(Handler& data)
    {
        auto& form = Get();
        if (form.GetFormID() == 0 || form.GetDelete()) {
            throw std::logic_error("Registration requires an assigned ID and a live draft.");
        }
        if (!data.AddFormToDataHandler(&form)) {
            return false;
        }
        // On success the data handler owns the form. Never roll it back.
        static_cast<void>(form_.release());
        return true;
    }

private:
    std::unique_ptr<Form, Rollback> form_;
};

}
