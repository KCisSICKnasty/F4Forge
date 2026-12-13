#include "related_form.h"
#include <format>

namespace f4forge::forms {
struct RecordSignature {
    RE::ENUM_FORM_ID type;
};
}

// The CommonLib formatter predates the const format requirement in C++23.
// Keep the parsed state and call its non-const member on a private copy.
template<>
struct std::formatter<f4forge::forms::RecordSignature> : std::formatter<RE::ENUM_FORM_ID> {
    auto format(f4forge::forms::RecordSignature value, std::format_context& context) const
    {
        std::formatter<RE::ENUM_FORM_ID> copy = *this;
        return copy.format(value.type, context);
    }
};

namespace f4forge::forms {
namespace {

template<class Registry>
DataValue RegistrySize(const Registry& registry)
{
    const auto& [map, lock] = registry;
    const RE::BSAutoReadLock guard{lock};
    return map != nullptr ? DataValue(map->size()) : DataValue(nullptr);
}

RE::ENUM_FORM_ID TypeId(const DataValue& value)
{
    constexpr auto last = std::to_underlying(RE::ENUM_FORM_ID::kTotal) - 1;
    return static_cast<RE::ENUM_FORM_ID>(ReadUnsigned(value, "type", last));
}

const FormComponent component("forms.registry_queries", [](RouteSet& routes) {
    routes.Add("forms.registry_counts", [](const DataValue&) {
        World().Require();
        auto* data = RE::TESDataHandler::GetSingleton();
        if (data == nullptr) {
            throw std::runtime_error("Game data is unavailable.");
        }
        const auto* defaults = RE::BGSDefaultObject::GetSingleton();
        return DataValue{{"byId", RegistrySize(RE::TESForm::GetAllForms())},
            {"byEditorId", RegistrySize(RE::TESForm::GetAllFormsByEditorID())},
            {"keywords", data->GetFormArray<RE::BGSKeyword>().size()},
            {"defaultRecords", defaults ? DataValue(defaults->size()) : DataValue(nullptr)}};
    });
    routes.Add("forms.default_record", [](const DataValue& arguments) {
        const auto generation = World().Require();
        const auto index = ReadUnsigned(arguments.at("index"), "index", UINT32_MAX);
        const auto* records = RE::BGSDefaultObject::GetSingleton();
        if (records == nullptr || index >= records->size()) {
            return DataValue(nullptr);
        }
        return FormResult((*records)[static_cast<std::uint32_t>(index)], generation);
    });
    routes.Add("forms.check_mods_loaded", [](const DataValue& arguments) {
        World().Require();
        auto* data = RE::TESDataHandler::GetSingleton();
        if (data == nullptr) {
            throw std::runtime_error("Game data is unavailable.");
        }
        return DataValue(data->CheckModsLoaded(arguments.at("everModded").get<bool>()));
    });
    routes.Add("forms.diagnostics", OnForm([](RE::TESForm& form, const DataValue&) {
        const auto type = form.GetFormType();
        if (type < RE::ENUM_FORM_ID::kNONE || type >= RE::ENUM_FORM_ID::kTotal
            || RE::TESForm::GetFormTypeString(type) == nullptr) {
            throw std::runtime_error("The form type has no signature.");
        }
        const auto* objectTemplate = form.GetObjectTemplate();
        const auto& names = RE::TESFullName::GetSparseFullNameMap();
        const auto name = names.find(&form);
        DataValue sparseName = nullptr;
        if (name != names.end()) {
            sparseName = std::string(name->second.c_str());
        }
        return DataValue{{"signature", std::to_string(type)},
            {"label", std::format("{} [{:08X}]", RecordSignature{type}, form.GetFormID())},
            {"referenceCount", form.GetRefCount()},
            {"isReference", std::as_const(form).IsReference() != nullptr},
            {"deleteFlag", form.GetDelete()},
            {"inGameFlags", form.inGameFormFlags},
            {"templateCount", objectTemplate ? DataValue(objectTemplate->items.size()) : DataValue(nullptr)},
            {"sparseName", std::move(sparseName)}};
    }));
    routes.Add("forms.compare", OnFormPair([](RE::TESForm& left, RE::TESForm& right, const DataValue&) {
        return RE::TESForm::FormSortFunc{}(&left, &right);
    }));
    routes.Add("forms.matches_types", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto first = TypeId(arguments.at("first"));
        const auto exclude = arguments.at("exclude").get<bool>();
        if (!arguments.contains("second") || arguments.at("second").is_null()) {
            return exclude ? form.IsNot(first) : form.Is(first);
        }
        const auto second = TypeId(arguments.at("second"));
        return exclude ? form.IsNot(first, second) : form.Is(first, second);
    }));
});

}
}
