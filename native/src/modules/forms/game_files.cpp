#include "file_lookup.h"
#include "form_routes.h"

namespace f4forge::forms {
namespace {

RE::TESDataHandler& GameData()
{
    World().Require();
    auto* data = RE::TESDataHandler::GetSingleton();
    if (data == nullptr) {
        throw std::runtime_error("Game data is unavailable.");
    }
    return *data;
}

DataValue FileInfo(const RE::TESFile* file)
{
    if (file == nullptr) {
        return nullptr;
    }
    DataValue lightIndex = nullptr;
    if (file->IsActive() && file->IsLight()) {
        lightIndex = file->GetSmallFileCompileIndex();
    }
    return {{"name", std::string(file->GetFilename())},
        {"isActive", file->IsActive()},
        {"isLight", file->IsLight()},
        {"compileIndex", file->GetCompileIndex()},
        {"lightIndex", lightIndex}};
}

const FormComponent component("forms.game_files", [](RouteSet& routes) {
    routes.Add("forms.file", [](const DataValue& arguments) {
        auto& data = GameData();
        const auto plugin = GameFileName(arguments);
        return FileInfo(data.LookupModByName(plugin));
    });
    routes.Add("forms.loaded_file", [](const DataValue& arguments) {
        auto& data = GameData();
        return FileInfo(LoadedFile(data, arguments));
    });
    routes.Add("forms.id_in_use", [](const DataValue& arguments) {
        return DataValue(GameData().IsFormIDInuse(RequiredFormId(arguments, "formId")));
    });
    routes.Add("forms.source", OnForm([](RE::TESForm& form, const DataValue&) {
        const auto* origin = form.GetFile(0);
        DataValue localId = nullptr;
        // CommonLib assumes a valid source file and strips its compile index.
        if (!form.IsCreated() && origin != nullptr && origin->IsActive() && origin->IsFormInMod(form.GetFormID())) {
            localId = form.GetLocalFormID();
        }
        return DataValue{{"origin", FileInfo(origin)},
            {"lastFile", FileInfo(form.GetFile())},
            {"descriptionOwner", FileInfo(form.GetDescriptionOwnerFile())},
            {"revertFile", FileInfo(form.GetRevertFile())},
            {"localId", localId}};
    }));
});

}
}
