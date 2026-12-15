#include "../create_record.h"
#include "../recipe_record.h"
#include "recipe_archive.h"

namespace f4forge::forms {
namespace {

const FormComponent recipeQueries("forms.recipes", [](RouteSet& routes) {
    routes.Add("forms.constructible_object", OnForm(ReadRecipe));
});

DataValue CreateRecipe(FormCreationRegistry& registry, const DataValue& args)
{
    if (RecipeFields(args.at("fields")).HasReferences()) {
        World().Require(RequiredSession(args, "referenceSession"));
    }
    return Create<RE::BGSConstructibleObject, Apply, false>(registry, args);
}

const FormTypeRegistration registration({
    .signature = "COBJ",
    .route = "forms.create_cobj",
    .create = CreateRecipe,
    .archive = {.visitFields = VisitRecipeFields}
});

}
}
