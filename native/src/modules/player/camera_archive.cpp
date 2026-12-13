#include "camera_archive.h"
#include "archive_access.h"
#include "engine.h"

namespace f4forge::player
{
namespace
{
struct ArchiveEngine : Engine
{
    using SaveBuffer = RE::BGSSaveFormBuffer;
    using LoadBuffer = RE::BGSLoadFormBuffer;
};
}

void SaveCameraState(RE::CameraState id, RE::BGSSaveFormBuffer& buffer)
{
    ArchiveAccess<ArchiveEngine>::Save(id, buffer);
}

void LoadCameraState(RE::CameraState id, RE::BGSLoadFormBuffer& buffer)
{
    ArchiveAccess<ArchiveEngine>::Load(id, buffer);
}

void RevertCameraState(RE::CameraState id, RE::BGSLoadFormBuffer& buffer)
{
    ArchiveAccess<ArchiveEngine>::Revert(id, buffer);
}
}
