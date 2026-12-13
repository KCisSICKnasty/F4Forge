#include "related_form.h"
#include <cmath>
#include <functional>

namespace f4forge::forms {
namespace {

float ReadDimension(const DataValue& value, bool allowNegative = false)
{
    if (!value.is_number()) {
        throw std::invalid_argument("A numeric spline value is required.");
    }
    const auto result = value.get<float>();
    if (!std::isfinite(result) || (!allowNegative && result < 0)) {
        throw std::invalid_argument("Invalid spline dimension.");
    }
    return result;
}

const FormComponent component("forms.extra_comparison", [](RouteSet& routes) {
    routes.Add("forms.compare_extras", OnFormPair([](RE::TESForm& form, RE::TESForm& other,
                                                    const DataValue&) -> DataValue {
        const auto left = RequireType<RE::TESObjectREFR>(form).extraList;
        const auto right = RequireType<RE::TESObjectREFR>(other).extraList;
        if (!left || !right || left.get() == right.get()) {
            return nullptr;
        }
        return left->CompareList(right.get(), [](const RE::BSExtraData* entry) {
            return entry != nullptr;
        });
    }));

    routes.Add("forms.compare_extra", OnFormPair([](RE::TESForm& form, RE::TESForm& other,
                                                   const DataValue& arguments) -> DataValue {
        const auto id = ReadUnsigned(arguments.at("typeId"), "typeId", RE::EXTRA_DATA_TYPE::kTotal - 1);
        if (id == 0) {
            throw std::invalid_argument("A concrete extra data type is required.");
        }
        const auto type = static_cast<RE::EXTRA_DATA_TYPE>(id);
        const auto left = RequireType<RE::TESObjectREFR>(form).extraList;
        const auto right = RequireType<RE::TESObjectREFR>(other).extraList;
        if (!left || !right || left.get() == right.get()) {
            return nullptr;
        }

        // Borrow entries only while both lists are locked in a consistent order.
        const bool leftFirst = std::less<>{}(left.get(), right.get());
        const RE::BSAutoReadLock first{(leftFirst ? left : right)->extraRWLock};
        const RE::BSAutoReadLock second{(leftFirst ? right : left)->extraRWLock};
        const auto* source = left->extraData.GetByType(type);
        const auto* target = right->extraData.GetByType(type);
        if (source == nullptr || target == nullptr) {
            return nullptr;
        }
        return {{"engine", source->CompareImpl(*target)}, {"forUi", source->CompareForUI(target)}};
    }));

    routes.Add("forms.set_spline", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        auto thickness = ReadDimension(arguments.at("thickness"));
        auto slack = ReadDimension(arguments.at("slack"), true);
        RE::NiPoint3 size{};
        const bool hasSize = arguments.contains("halfExtents") && !arguments.at("halfExtents").is_null();
        if (hasSize) {
            const auto& extents = arguments.at("halfExtents");
            size.x = ReadDimension(extents.at("x"));
            size.y = ReadDimension(extents.at("y"));
            size.z = ReadDimension(extents.at("z"));
        }
        const bool hasEnd = arguments.contains("detachedEnd") && !arguments.at("detachedEnd").is_null();
        bool detached = hasEnd && arguments.at("detachedEnd").get<bool>();
        const auto list = RequireType<RE::TESObjectREFR>(form).extraList;
        if (!list || !list->HasType(RE::EXTRA_DATA_TYPE::kBendableSplineParams)) {
            return false;
        }
        return list->SetBendableSplineInfo(&thickness, &slack, hasSize ? &size : nullptr, hasEnd ? &detached : nullptr);
    }));

    routes.Add("forms.refresh_instance_name", OnForm([](RE::TESForm& form, const DataValue&) {
        auto& owner = RequireType<RE::TESObjectREFR>(form);
        const auto list = owner.extraList;
        auto* base = owner.GetObjectReference();
        if (!list || base == nullptr) {
            return false;
        }
        auto* mods = list->GetByType<RE::BGSObjectInstanceExtra>();
        const auto* instance = list->GetByType<RE::ExtraInstanceData>();
        if (mods == nullptr || instance == nullptr || instance->base != base || !instance->data) {
            return false;
        }
        const auto data = instance->data;
        list->SetDisplayNameFromInstanceData(mods, base, data);
        return true;
    }));
});

}
}
