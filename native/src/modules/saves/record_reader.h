#pragma once

#include "save_data_store.h"

namespace f4forge::saves {

// The two 16-bit lengths and one 32-bit length precede nonempty IDs and keys.
inline constexpr std::size_t EntryHeaderBytes = 8;
inline constexpr std::size_t MaxRecordBytes = EntryHeaderBytes + MaxPluginIdBytes + MaxKeyBytes + MaxValueBytes;

template <class Reader, class Report>
void ReadRecords(const Reader& reader, SaveDataStore& store, Report report)
{
    std::uint32_t type = 0;
    std::uint32_t version = 0;
    std::uint32_t length = 0;
    while (reader.GetNextRecordInfo(type, version, length)) {
        // F4SE skips unread bytes on GetNextRecordInfo. Never allocate from an unchecked header.
        if (type != EntryRecordType || version != EntryRecordVersion) {
            report("unknown record type or version");
            continue;
        }
        if (length < EntryHeaderBytes + 2 || length > MaxRecordBytes) {
            report("invalid record size");
            continue;
        }
        Bytes payload(length);
        if (reader.ReadRecordData(payload.data(), length) != length) {
            report("truncated record");
            continue;
        }
        if (const auto error = store.Load(type, version, payload)) {
            report(*error);
        }
    }
}

}
