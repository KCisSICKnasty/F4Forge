#include "related_form.h"

namespace f4forge::forms {
namespace {

const FormComponent component("forms.reference_extras", [](RouteSet& routes) {
    routes.Add("forms.has_reference_extra", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto& owner = RequireType<RE::TESObjectREFR>(form);
        const auto type = ReadUnsigned(arguments.at("typeId"), "typeId", RE::EXTRA_DATA_TYPE::kTotal - 1);
        return owner.extraList && owner.extraList->HasType(static_cast<RE::EXTRA_DATA_TYPE>(type));
    }));
    routes.Add("forms.reference_extras", OnForm([](RE::TESForm& form, const DataValue&) {
        auto& owner = RequireType<RE::TESObjectREFR>(form);
        const auto list = owner.extraList;
        auto types = DataValue::array();
        DataValue display = nullptr;
        DataValue primitiveType = nullptr;
        if (list) {
            // Keep the list locked during enumeration, then release it before engine calls.
            {
                const RE::BSAutoReadLock lock{list->extraRWLock};
                for (int index = 0; index < RE::EXTRA_DATA_TYPE::kTotal; ++index) {
                    if (list->extraData.HasType(static_cast<RE::EXTRA_DATA_TYPE>(index))) {
                        types.push_back(index);
                    }
                }
            }
            auto* base = owner.GetObjectReference();
            if (base != nullptr && list->HasType<RE::ExtraTextDisplayData>()) {
                if (auto* text = list->GetByType<RE::ExtraTextDisplayData>()) {
                    display = std::string(text->GetDisplayName(base).c_str());
                }
            }
            if (auto* primitive = list->GetPrimitive()) {
                primitiveType = std::to_underlying(*primitive->type);
            }
        }
        return DataValue{{"types", std::move(types)}, {"displayName", display}, {"primitiveType", primitiveType}};
    }));
});

}
}
