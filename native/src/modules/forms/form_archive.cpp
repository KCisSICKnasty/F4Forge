#include "form_archive.h"

namespace f4forge::forms {

template class ArchiveReader<RE::TESFile, RE::NiFile::OpenMode::kReadOnly>;

bool FindRecord(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    return form.FindInFileFast(&file);
}

bool LoadRecord(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    return form.Load(&file);
}

bool LoadPartialRecord(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    return form.LoadPartial(&file);
}

bool LoadRecordEdit(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    return form.LoadEdit(&file);
}

void LoadBounds(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    form.LoadObjectBound(&file);
}

void LoadPreview(RE::TESForm& form, RE::TESFile& file)
{
    RequireEngineThread();
    form.LoadPreviewTransform(&file);
}

void SaveBounds(RE::TESForm& form)
{
    RequireEngineThread();
    form.SaveObjectBound();
}

void SavePreview(RE::TESForm& form, RE::CHUNK_ID chunk)
{
    RequireEngineThread();
    form.SavePreviewTransform(chunk);
}

void RevertRecord(RE::TESForm& form, RE::BGSLoadFormBuffer& buffer)
{
    RequireEngineThread();
    form.Revert(&buffer);
}

bool RecordBelongsTo(RE::TESForm& form, RE::FORM& group, bool allowParents, bool currentOnly)
{
    RequireEngineThread();
    return form.BelongsInGroup(&group, allowParents, currentOnly);
}

RE::FORM MakeRecordGroup(RE::TESForm& form, RE::FORM_GROUP* parent)
{
    RequireEngineThread();
    RE::FORM group{};
    form.CreateGroupData(&group, parent);
    return group;
}

std::uint32_t CompileLocalId(RE::TESFile& file, std::uint32_t localId)
{
    RequireEngineThread();
    if (!file.IsActive() || localId == 0 || localId > (file.IsLight() ? 0xfffU : 0xffffffU)) {
        throw std::invalid_argument("An active file and a valid local ID are required.");
    }
    RE::TESForm::AddCompileIndex(localId, &file);
    return localId;
}

}
