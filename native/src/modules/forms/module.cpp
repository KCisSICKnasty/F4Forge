#include "file_lookup.h"
#include "engine.h"
#include "components.h"
#include "../game_events/runtime.h"

namespace f4forge::forms {
namespace {

std::unique_ptr<Service>& ActiveService()
{
    static std::unique_ptr<Service> service;
    return service;
}

Backend Engine()
{
    Backend backend;
    backend.describe = [](std::uint32_t id) {
        return Describe(id != 0 ? RE::TESForm::GetFormByID(id) : nullptr);
    };
    backend.resolve = [](const DataValue& arguments) {
        if (arguments.contains("editorId")) {
            const auto editorId = arguments.at("editorId").get<std::string>();
            if (editorId.empty() || editorId.size() > 256 || editorId.find('\0') != std::string::npos) {
                throw std::invalid_argument("A valid editor ID is required.");
            }
            return Describe(RE::TESForm::GetFormByEditorID(RE::BSFixedString(editorId)));
        }
        auto* data = RE::TESDataHandler::GetSingleton();
        return Describe(data != nullptr ? ResolvePluginForm(*data, arguments) : nullptr);
    };
    backend.reference = [](std::uint32_t id) {
        return WithForm(id, [](RE::TESForm& form) {
            auto* reference = form.As<RE::TESObjectREFR>();
            if (reference == nullptr) {
                throw std::invalid_argument("The supplied form is not a world reference.");
            }
            const auto position = reference->GetPosition();
            const auto* base = reference->GetObjectReference();
            const auto* cell = reference->GetParentCell();
            const auto* location = reference->GetCurrentLocation();
            return DataValue{{"baseFormId", base != nullptr ? base->GetFormID() : 0},
                {"cellFormId", cell != nullptr ? cell->GetFormID() : 0},
                {"locationFormId", location != nullptr ? location->GetFormID() : 0},
                {"position", {{"x", position.x}, {"y", position.y}, {"z", position.z}}}};
        });
    };
    return backend;
}

const game_events::AdapterRegistration adapter({"forms.session",
    [](game_events::Runtime& runtime, const game_events::Message& message) {
        if (message.Is(game_events::MessageType::PreLoadGame)) {
            World().Ready(false);
            World().Reset();
        } else if (message.Is(game_events::MessageType::NewGame)) {
            World().Reset();
            World().Ready(runtime.DataReady());
        } else if (message.Is(game_events::MessageType::GameDataReady) || message.Is(game_events::MessageType::PostLoadGame)) {
            World().Ready(runtime.DataReady());
        }
    },
    [] { World().Ready(false); }, -100});

const ComponentRegistration component({"forms",
    [](Channel& channel, const std::filesystem::path&) {
        ActiveService() = std::make_unique<Service>(channel, World(), Engine());
    },
    [] {
        World().Ready(false);
        ActiveService().reset();
    }});

}
}
