#include "form_routes.h"

namespace f4forge::forms {
namespace {

const FormComponent component("forms.form_text", [](RouteSet& routes) {
    routes.Add("forms.text", OnForm([](RE::TESForm& form, const DataValue&) {
        const auto* name = form.As<RE::TESFullName>();
        auto* description = form.As<RE::TESDescription>();
        DataValue text = nullptr;
        if (description != nullptr) {
            RE::BSString buffer;
            description->GetDescription(buffer, &form);
            text = buffer.c_str() != nullptr ? buffer.c_str() : "";
        }
        const auto* editorId = form.GetFormEditorID();
        const auto* type = form.GetObjectTypeName();
        return DataValue{{"fullName", std::string(RE::TESFullName::GetFullName(form))},
            {"fullNameLength", name != nullptr ? DataValue(name->GetFullNameLength()) : DataValue(nullptr)},
            {"description", std::move(text)},
            {"editorId", editorId != nullptr ? editorId : ""},
            {"editorIdLength", form.GetFormEditorIDLength()},
            {"objectTypeName", type != nullptr ? type : ""}};
    }));
    routes.Add("forms.set_full_name", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto value = arguments.at("name").get<std::string>();
        if (value.size() > 4096 || value.find('\0') != std::string::npos) {
            throw std::invalid_argument("A name must fit in 4096 UTF-8 bytes and contain no nulls.");
        }
        if (form.As<RE::TESFullName>() == nullptr) {
            throw std::invalid_argument("The supplied form has no writable full name component.");
        }
        RE::TESFullName::SetFullName(form, value);
        return std::string(RE::TESFullName::GetFullName(form));
    }));
});

}
}
