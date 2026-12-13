#pragma once

#include "draft_record.h"
#include <RE/Fallout.h>
#include <optional>
#include <string>

namespace f4forge::forms {

using FormDraft = DraftRecord<RE::TESForm, RE::TESDataHandler>;
using CopyMap = RE::BSTHashMap<RE::TESForm*, RE::TESForm*>;

struct DefaultFactoryInfo {
    RE::ENUM_FORM_ID type;
    std::string formName;
    std::string objectName;
    RE::OBJECT_TYPE objectType;
    RE::OBJECT_CATEGORY_TYPE category;
};

DefaultFactoryInfo DescribeDefaultFactory();
FormDraft NewDefaultRecord(FormDraft::Rollback rollback);
FormDraft NewNamedDefault(FormDraft::Rollback rollback, const std::string& name,
    RE::ENUM_FORM_ID type, const std::optional<std::string>& description = std::nullopt);
FormDraft NewKeywordRecord(FormDraft::Rollback rollback);
FormDraft NewRecord(FormDraft::Rollback rollback, RE::ENUM_FORM_ID type);
FormDraft DuplicateRecord(FormDraft::Rollback rollback, RE::TESForm& source, bool copyEditorId, CopyMap& copies);
bool AssignEditorId(FormDraft& draft, const std::string& editorId);

}
