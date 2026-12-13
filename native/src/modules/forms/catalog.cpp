#include "form_routes.h"
#include <array>

namespace f4forge::forms {
namespace {

const FormComponent component("forms.catalog", [](RouteSet& routes) {
    routes.Add("forms.file_indices", [](const DataValue& arguments) {
        World().Require();
        const auto plugin = arguments.at("plugin").get<std::string>();
        if (plugin.empty() || plugin.size() > 260 || plugin.find_first_of("/\\\r\n:") != std::string::npos
            || plugin.find('\0') != std::string::npos) {
            throw std::invalid_argument("A game plugin filename is required.");
        }
        auto* data = RE::TESDataHandler::GetSingleton();
        if (data == nullptr) {
            throw std::runtime_error("Game data is unavailable.");
        }
        const auto known = data->GetModIndex(plugin);
        const auto regular = data->GetLoadedModIndex(plugin);
        const auto light = data->GetLoadedLightModIndex(plugin);
        return DataValue{{"knownIndex", known ? DataValue(*known) : DataValue(nullptr)},
            {"loadedIndex", regular ? DataValue(*regular) : DataValue(nullptr)},
            {"lightIndex", light ? DataValue(*light) : DataValue(nullptr)}};
    });
    routes.Add("forms.types", [](const DataValue&) {
        World().Require();
        auto result = DataValue::array();
        for (const auto& entry : RE::TESForm::GetFormEnumString()) {
            if (entry.formString != nullptr && entry.formString[0] != '\0') {
                result.push_back(DataValue{{"id", std::to_underlying(entry.formID)},
                    {"signature", entry.formString}, {"code", entry.formCode}});
            }
        }
        return result;
    });
    routes.Add("forms.details", OnForm([](RE::TESForm& form, const DataValue&) {
        std::array<char, 4096> buffer{};
        form.GetFormDetailedString(buffer.data(), static_cast<std::uint32_t>(buffer.size()));
        buffer.back() = '\0';
        return std::string(buffer.data());
    }));
    routes.Add("forms.subtag_text", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto tag = arguments.at("tag").get<std::string>();
        if (tag.empty() || tag.size() > 256 || tag.find('\0') != std::string::npos) {
            throw std::invalid_argument("A valid text subtag is required.");
        }
        const RE::BSFixedString key(tag);
        const auto* value = form.GetTextForParsedSubTag(key);
        return value != nullptr ? DataValue(value) : DataValue(nullptr);
    }));
    routes.Add("forms.is_child_type", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto type = ReadUnsigned(arguments.at("typeId"), "typeId", std::to_underlying(RE::ENUM_FORM_ID::kTotal) - 1);
        return form.IsFormTypeChild(static_cast<std::uint8_t>(type));
    }));
    routes.Add("forms.collected_keywords", OnForm([](RE::TESForm& form, const DataValue&) {
        const auto* reference = form.As<RE::TESObjectREFR>();
        const auto* source = reference != nullptr ? reference->GetObjectReference() : &form;
        const auto* keywords = source != nullptr ? source->As<RE::BGSKeywordForm>() : nullptr;
        if (keywords == nullptr) {
            throw std::invalid_argument("The supplied form does not have keywords.");
        }
        RE::BSScrapArray<const RE::BGSKeyword*> collected;
        keywords->CollectAllKeywords(collected, nullptr);
        auto result = DataValue::array();
        for (const auto* keyword : collected) {
            if (keyword != nullptr) {
                result.push_back(keyword->GetFormID());
            }
        }
        return result;
    }));
});

}
}
