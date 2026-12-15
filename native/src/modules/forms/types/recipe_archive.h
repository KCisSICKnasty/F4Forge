#pragma once

#include "../recipe.h"
#include "../saved_declarations.h"

namespace f4forge::forms {

inline void VisitRecipeFields(DataValue& fields, const VisitReference& visit)
{
    static_cast<void>(RecipeFields(fields));
    for (const auto* name : {"createdItemId", "benchKeywordId"}) {
        if (HasFormField(fields, name)) {
            visit(fields.at(name));
        }
    }
    if (HasFormField(fields, "requiredItems")) {
        for (auto& entry : fields.at("requiredItems")) {
            visit(entry.at("formId"));
        }
    }
}

}
