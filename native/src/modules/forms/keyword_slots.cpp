#include "related_form.h"

namespace f4forge::forms {
namespace {

const RE::BGSKeywordForm& DirectKeywords(RE::TESForm& form)
{
    if (const auto* reference = form.As<RE::TESObjectREFR>()) {
        auto* base = reference->GetObjectReference();
        if (base == nullptr) {
            throw std::invalid_argument("The reference has no base object.");
        }
        return RequireType<RE::BGSKeywordForm>(*base);
    }
    return RequireType<RE::BGSKeywordForm>(form);
}

const FormComponent component("forms.keyword_slots", [](RouteSet& routes) {
    routes.Add("forms.list_index", OnFormPair([](RE::TESForm& form, RE::TESForm& item, const DataValue&) {
        const auto index = RequireType<RE::BGSListForm>(form).GetItemIndex(item);
        return index ? DataValue(*index) : DataValue(nullptr);
    }));
    routes.Add("forms.add_list_entry", OnFormPair([](RE::TESForm& form, RE::TESForm& item, const DataValue&) {
        auto& list = RequireType<RE::BGSListForm>(form);
        if (&item == &form || list.ContainsItem(&item)) {
            return false;
        }
        list.AddScriptAddedForm(&item);
        return list.ContainsItem(&item);
    }));
    routes.Add("forms.keyword_slots", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto index = ReadUnsigned(arguments.at("index"), "index", UINT32_MAX);
        const auto& slots = DirectKeywords(form);
        const auto* fallback = slots.GetDefaultKeyword();
        const auto* keyword = slots.GetKeywordAt(static_cast<std::uint32_t>(index)).value_or(nullptr);
        return DataValue{{"count", slots.GetNumKeywords()},
            {"defaultId", fallback != nullptr ? DataValue(fallback->GetFormID()) : DataValue(nullptr)},
            {"keywordId", keyword != nullptr ? DataValue(keyword->GetFormID()) : DataValue(nullptr)}};
    }));
    routes.Add("forms.keyword_index", OnFormPair([](RE::TESForm& form, RE::TESForm& other, const DataValue&) {
        const auto index = DirectKeywords(form).GetKeywordIndex(&RequireType<RE::BGSKeyword>(other));
        return index ? DataValue(*index) : DataValue(nullptr);
    }));
    routes.Add("forms.keyword_text", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto text = arguments.at("text").get<std::string>();
        if (text.empty() || text.size() > 256 || text.find('\0') != std::string::npos) {
            throw std::invalid_argument("A valid keyword editor ID is required.");
        }
        const auto& slots = DirectKeywords(form);
        if (arguments.at("substring").get<bool>()) {
            return slots.ContainsKeywordString(text);
        }
        return slots.HasKeywordString(text);
    }));
    routes.Add("forms.typed_keyword_index", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto group = static_cast<RE::KeywordType>(ReadUnsigned(
            arguments.at("group"), "group", std::to_underlying(RE::KeywordType::kTotal) - 1));
        const auto& keyword = RequireType<RE::BGSKeyword>(form);
        const auto tables = RE::BGSKeyword::GetTypedKeywords();
        if (!tables) {
            return DataValue(nullptr);
        }
        // The engine helper uses a 16-bit loop counter and reserves 0xffff for absence.
        if ((*tables)[std::to_underlying(group)].size() > UINT16_MAX) {
            throw std::runtime_error("The typed keyword table exceeds its index range.");
        }
        const auto index = RE::BGSKeyword::GetIndexForTypedKeyword(&keyword, group);
        return index == UINT16_MAX ? DataValue(nullptr) : DataValue(index);
    }));
    routes.Add("forms.set_keyword", OnFormPair([](RE::TESForm& form, RE::TESForm& other, const DataValue& arguments) {
        auto& keyword = RequireType<RE::BGSKeyword>(other);
        const auto present = arguments.at("present").get<bool>();
        if (auto* reference = form.As<RE::TESObjectREFR>()) {
            if (present) {
                reference->AddKeyword(&keyword);
            } else {
                reference->RemoveKeyword(&keyword);
            }
            return reference->HasKeywordHelper(&keyword, nullptr);
        }
        auto& slots = RequireType<RE::BGSKeywordForm>(form);
        if (slots.HasKeywordID(keyword.GetFormID()) != present) {
            if (present) {
                slots.AddKeyword(&keyword);
            } else {
                slots.RemoveKeyword(&keyword);
            }
        }
        return slots.HasKeyword(&keyword);
    }));
});

}
}
