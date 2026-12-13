#include "perk_entries.h"
#include "perk_entry_list.h"
#include "../diagnostics/store.h"
#include <F4SE/Version.h>
#include <RE/Fallout.h>
#include <REL/ID.h>
#include <cstring>

namespace f4forge::actors::progression {
namespace {

template<std::size_t Size>
void RequireInstructions(std::uintptr_t address, const std::uint8_t (&expected)[Size])
{
    diagnostics::CheckCode(address);
    diagnostics::CheckReadable(address, Size);
    if (std::memcmp(reinterpret_cast<const void*>(address), expected, Size) != 0) {
        throw std::runtime_error("The perk visitor calling convention could not be verified.");
    }
}

void RequireVisitorContract(const RE::Actor& actor)
{
    if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
        throw std::runtime_error("Perk entry enumeration is verified only for Fallout 4 1.11.240.");
    }
    std::uintptr_t table = 0;
    std::memcpy(&table, &actor, sizeof(table));
    const auto method = diagnostics::CheckVtableSlot(table, 0x10C);
    if (method != REL::ID(2230129).address()) {
        throw std::runtime_error("Unexpected actor perk enumeration override.");
    }

    // Verify the currentProcess branch and the iterator's slot-zero call and continue test.
    constexpr std::uint8_t dispatch[] = {
        0x48, 0x8B, 0x89, 0x00, 0x03, 0x00, 0x00, 0x48, 0x85, 0xC9,
        0x0F, 0x85, 0xF0, 0x9C, 0x0A, 0x00, 0xC3
    };
    constexpr std::uint8_t visit[] = {
        0x48, 0x8B, 0x06, 0x48, 0x8B, 0xCE, 0x48, 0x8B, 0x13,
        0xFF, 0x10, 0x83, 0xF8, 0x01, 0x75, 0x09
    };
    RequireInstructions(method, dispatch);
    RequireInstructions(REL::ID(2232513).address() + 0x50, visit);
}

}

DataValue ReadPerkEntries(RE::Actor& actor, std::uint8_t entryPoint, std::uint64_t generation)
{
    RequireVisitorContract(actor);
    RE::PerkEntryVisitor visitor;
    actor.ForEachPerkEntry(entryPoint, visitor);
    PerkEntryList entries(visitor);
    if (entries.Complete()) {
        return DataValue::array();
    }

    const auto* data = RE::TESDataHandler::GetSingleton();
    if (data == nullptr) {
        throw std::runtime_error("Perk definitions are unavailable.");
    }
    const auto& perks = data->formArrays[std::to_underlying(RE::ENUM_FORM_ID::kPERK)];
    for (auto* form : perks) {
        if (form == nullptr || form->IsDeleted()) {
            continue;
        }
        const auto* perk = form->As<RE::BGSPerk>();
        if (perk == nullptr) {
            continue;
        }
        for (std::uint32_t index = 0; index < perk->perkEntries.size(); ++index) {
            entries.Match(perk->perkEntries[index], perk->GetFormID(), index);
        }
        if (entries.Complete()) {
            break;
        }
    }
    return entries.Snapshot(generation);
}

}
