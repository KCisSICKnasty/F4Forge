#include "form_routes.h"

namespace f4forge::forms {
namespace {

const FormComponent component("forms.form_state", [](RouteSet& routes) {
    routes.Add("forms.state", OnForm([](RE::TESForm& form, const DataValue&) {
        return DataValue{
            {"flags", form.GetFormFlags()},
            {"isCreated", form.IsCreated()},
            {"isDeleted", form.IsDeleted()},
            {"isDisabled", form.IsDisabled()},
            {"isInitialized", form.IsInitialized()},
            {"isKnown", form.GetKnown()},
            {"isPlayable", form.GetPlayable(nullptr)},
            {"isDangerous", form.GetDangerous()},
            {"isObstacle", form.GetObstacle()},
            {"isOnLocalMap", form.GetOnLocalMap()},
            {"mustUpdate", form.GetMustUpdate()},
            {"isIgnoredBySandbox", form.GetIgnoredBySandbox()},
            {"isAvailable", form.QAvailableInGame()},
            {"hasCurrents", form.QHasCurrents()},
            {"isLodLandObject", form.QIsLODLandObject()}};
    }));
    routes.Add("forms.classification", OnForm([](RE::TESForm& form, const DataValue&) {
        return DataValue{
            {"typeCode", form.GetFormCode()},
            {"typeId", std::to_underlying(form.GetFormType())},
            {"isActor", form.IsActor()},
            {"isAlchemyItem", form.IsAlchemyItem()},
            {"isBoundObject", form.IsBoundObject()},
            {"isObject", form.IsObject()},
            {"isMagicItem", form.IsMagicItem()},
            {"isWater", form.IsWater()},
            {"isWeapon", form.IsWeapon()},
            {"isPlayer", form.IsPlayer()},
            {"isPlayerReference", form.IsPlayerRef()},
            {"isReference", form.IsReference() != nullptr},
            {"isHeadingMarker", form.IsHeadingMarker()},
            {"isHeadtrackMarker", form.IsHeadtrackMarker()},
            {"isParentForm", form.IsParentForm()},
            {"isParentFormTree", form.IsParentFormTree()}};
    }));
    routes.Add("forms.object_state", OnForm([](RE::TESForm& form, const DataValue&) -> DataValue {
        auto* object = form.As<RE::TESObject>();
        if (object == nullptr) {
            return nullptr;
        }
        const auto* bound = form.As<RE::TESBoundObject>();
        return {{"isAutoCalc", object->IsAutoCalc()},
            {"isBoundAnimObject", object->IsBoundAnimObject()},
            {"isMarker", object->IsMarker()},
            {"isOcclusionMarker", object->IsOcclusionMarker()},
            {"hasBaseInstanceData", bound != nullptr && bound->GetBaseInstanceData() != nullptr}};
    }));
    routes.Add("forms.set_on_local_map", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        form.SetOnLocalMap(arguments.at("visible").get<bool>());
        return form.GetOnLocalMap();
    }));
});

}
}
