#pragma once

#include "archive_reader.h"
#include <RE/Fallout.h>

namespace f4forge::forms {

using FormFileReader = ArchiveReader<RE::TESFile, RE::NiFile::OpenMode::kReadOnly>;

// Borrow the current engine cursor, group or buffer only for the matching callback.
bool FindRecord(RE::TESForm& form, RE::TESFile& file);
bool LoadRecord(RE::TESForm& form, RE::TESFile& file);
bool LoadPartialRecord(RE::TESForm& form, RE::TESFile& file);
bool LoadRecordEdit(RE::TESForm& form, RE::TESFile& file);
void LoadBounds(RE::TESForm& form, RE::TESFile& file);
void LoadPreview(RE::TESForm& form, RE::TESFile& file);
void SaveBounds(RE::TESForm& form);
void SavePreview(RE::TESForm& form, RE::CHUNK_ID chunk);
void RevertRecord(RE::TESForm& form, RE::BGSLoadFormBuffer& buffer);
bool RecordBelongsTo(RE::TESForm& form, RE::FORM& group, bool allowParents, bool currentOnly);
RE::FORM MakeRecordGroup(RE::TESForm& form, RE::FORM_GROUP* parent);
std::uint32_t CompileLocalId(RE::TESFile& file, std::uint32_t localId);

}
