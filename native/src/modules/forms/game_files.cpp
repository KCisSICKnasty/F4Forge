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
        const auto plugin = arguments.at("plugin").get<std::string>();
        if (plugin.empty() || plugin.size() > 260 || plugin.find_first_of("/\\\r\n:") != std::string::npos
            || plugin.find('\0') != std::string::npos) {
            throw std::invalid_argument("A game plugin filename is required.");
        }
        return FileInfo(data.LookupModByName(plugin));
    });
    routes.Add("forms.loaded_file", [](const DataValue& arguments) {
        auto& data = GameData();
        const auto light = arguments.at("light").get<bool>();
        const auto index = ReadUnsigned(arguments.at("index"), "index", light ? 0xfff : 0xfd);
        if (light) {
            return FileInfo(data.LookupLoadedLightModByIndex(static_cast<std::uint16_t>(index)));
        }
        return FileInfo(data.LookupLoadedModByIndex(static_cast<std::uint8_t>(index)));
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
