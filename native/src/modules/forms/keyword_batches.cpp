// CommonLib compares its signed copy cursor with an unsigned size. The
// attach-point route bounds that array before instantiating the copy.
#pragma warning(push)
#pragma warning(disable : 4018)
#include <RE/B/BGSTypedKeywordValue.h>
#pragma warning(pop)

#include "file_lookup.h"
#include "related_form.h"
#include <algorithm>

namespace f4forge::forms {
namespace {

using Keywords = std::vector<RE::BGSKeyword*>;

template<class Edit>
Channel::Handler EditKeywords(Edit edit)
{
    return OnForm([edit](RE::TESForm& form, const DataValue& arguments) {
        if (form.IsReference() != nullptr) {
            throw std::invalid_argument("Direct keyword edits require a base record.");
        }
        auto& slots = RequireType<RE::BGSKeywordForm>(form);
        const auto& ids = arguments.at("keywordIds");
        if (!ids.is_array() || ids.size() > 256) {
            throw std::invalid_argument("Expected at most 256 keyword IDs.");
        }

        // Validate every participant before CommonLib replaces the shared array.
        Keywords keywords;
        keywords.reserve(ids.size());
        for (const auto& id : ids) {
            const auto value = static_cast<std::uint32_t>(ReadUnsigned(id, "keywordId", UINT32_MAX));
            auto* keyword = value != 0 ? RE::TESForm::GetFormByID<RE::BGSKeyword>(value) : nullptr;
            if (keyword == nullptr || std::ranges::find(keywords, keyword) != keywords.end()) {
                throw std::invalid_argument("Expected distinct live keywords.");
            }
            keywords.push_back(keyword);
        }
        edit(slots, keywords);
        return slots.GetNumKeywords();
    });
}

const FormComponent component("forms.keyword_batches", [](RouteSet& routes) {
    routes.Add("forms.keyword_by_editor_id", [](const DataValue& arguments) {
        const auto session = World().Require();
        const auto id = arguments.at("editorId").get<std::string>();
        if (id.empty() || id.size() > 256 || id.find('\0') != std::string::npos) {
            throw std::invalid_argument("A valid keyword editor ID is required.");
        }
        return FormResult(RE::TESForm::GetFormByEditorID<RE::BGSKeyword>(RE::BSFixedString(id)), session);
    });
    routes.Add("forms.keyword_by_plugin", [](const DataValue& arguments) {
        const auto session = World().Require();
        const auto plugin = GameFileName(arguments);
        auto* data = RE::TESDataHandler::GetSingleton();
        if (data == nullptr) {
            throw std::runtime_error("Game data is unavailable.");
        }
        const auto* file = data->LookupModByName(plugin);
        if (file == nullptr || !file->IsActive()) {
            return DataValue(nullptr);
        }
        const auto localId = RequiredFormId(arguments, "localId");
        if (localId > (file->IsLight() ? 0xfffU : 0xffffffU)) {
            throw std::invalid_argument("The local keyword ID exceeds the plugin range.");
        }
        return FormResult(data->LookupForm<RE::BGSKeyword>(localId, plugin), session);
    });
    routes.Add("forms.default_keyword", [](const DataValue& arguments) {
        const auto session = World().Require();
        const auto index = ReadUnsigned(arguments.at("index"), "index", std::to_underlying(RE::DEFAULT_OBJECT::kTotal) - 1);
        const auto* manager = RE::BGSDefaultObjectManager::GetSingleton();
        if (manager == nullptr) {
            throw std::runtime_error("The default object manager is unavailable.");
        }
        return FormResult(manager->GetDefaultObject<RE::BGSKeyword>(static_cast<RE::DEFAULT_OBJECT>(index)), session);
    });
    routes.Add("forms.add_keywords", EditKeywords([](RE::BGSKeywordForm& slots, const Keywords& keywords) {
        if (!keywords.empty()) {
            slots.AddKeywords(keywords);
        }
    }));
    routes.Add("forms.remove_keywords", EditKeywords([](RE::BGSKeywordForm& slots, const Keywords& keywords) {
        if (!keywords.empty()) {
            slots.RemoveKeywords(keywords);
        }
    }));
    routes.Add("forms.replace_keywords", EditKeywords([](RE::BGSKeywordForm& slots, const Keywords& keywords) {
        slots.CopyKeywords(keywords);
    }));
    routes.Add("forms.has_attach_parent", OnFormPair([](RE::TESForm& form, RE::TESForm& other, const DataValue&) {
        auto& mod = RequireType<RE::BGSMod::Attachment::Mod>(form);
        return mod.attachParents.HasKeyword(&RequireType<RE::BGSKeyword>(other));
    }));
    routes.Add("forms.add_attach_parent", OnFormPair([](RE::TESForm& form, RE::TESForm& other, const DataValue&) {
        auto& parents = RequireType<RE::BGSMod::Attachment::Mod>(form).attachParents;
        auto& keyword = RequireType<RE::BGSKeyword>(other);
        constexpr auto group = RE::KeywordType::kAttachPoint;
        const auto tables = RE::BGSKeyword::GetTypedKeywords();
        if (!tables || (*tables)[std::to_underlying(group)].size() > UINT16_MAX) {
            throw std::runtime_error("The attach point group is unavailable or too large.");
        }
        if (RE::BGSKeyword::GetIndexForTypedKeyword(&keyword, group) == UINT16_MAX) {
            throw std::invalid_argument("The keyword is not a registered attach point.");
        }
        if (parents.size >= UINT16_MAX || (parents.size != 0 && parents.array == nullptr)) {
            throw std::runtime_error("The attach parent array is invalid or full.");
        }
        if (parents.HasKeyword(&keyword)) {
            return false;
        }
        parents.AddKeyword(&keyword);
        return parents.HasKeyword(&keyword);
    }));
});

}
}
