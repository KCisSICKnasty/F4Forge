#include "fixture.h"
#include "../../modules/forms/file_lookup.h"

namespace {

struct Files {
    unsigned LookupLoadedLightModByIndex(std::uint16_t index) const
    {
        return 0xfe000000U | (static_cast<unsigned>(index) << 12);
    }

    unsigned LookupLoadedModByIndex(std::uint8_t index) const
    {
        return static_cast<unsigned>(index) << 24;
    }
};

void Register(f4forge::game::Routes& routes)
{
    routes.Add("test.file", f4forge::forms::GameFileName);
    routes.Add("test.loaded", [](const f4forge::DataValue& arguments) {
        Files files;
        return f4forge::forms::LoadedFile(files, arguments);
    });
}

const f4forge::ComponentRegistration component(f4forge::game::MakeComponent<Register>("test.files"));

void CheckFiles(fixture::Fixture& test)
{
    using fixture::Require;
    Require(test.Value("test.file", {{"plugin", "Тест.esl"}}) == "Тест.esl", "Unicode filename changed.");
    test.Reject("test.file", {{"plugin", "  "}});
    test.Reject("test.file", {{"plugin", "a/b.esp"}});
    test.Reject("test.file", {{"plugin", std::string("a\0b", 3)}});
    test.Reject("test.file", {{"plugin", std::string(261, 'a')}});
    Require(test.Value("test.loaded", {{"light", false}, {"index", 0}}) == 0, "Index zero disappeared.");
    Require(test.Value("test.loaded", {{"light", false}, {"index", 253}}) == 0xfd000000U, "Wrong regular index.");
    Require(test.Value("test.loaded", {{"light", true}, {"index", 4095}}) == 0xfefff000U, "Wrong light index.");
    test.Reject("test.loaded", {{"light", false}, {"index", 254}});
    test.Reject("test.loaded", {{"light", true}, {"index", 4096}});
    test.Reject("test.loaded", {{"light", true}, {"index", -1}});
    test.Reject("test.loaded", {{"light", true}, {"index", 0.5}});
    test.Reject("test.loaded", {{"light", 0}, {"index", 0}});
}

}

int main()
{
    return fixture::Run(CheckFiles);
}
