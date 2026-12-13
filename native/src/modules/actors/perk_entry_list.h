#pragma once

#include "channel.h"
#include <unordered_map>
#include <vector>

namespace RE {

class BGSPerkEntry;

// CommonLib only declares this visitor. On 1.11.240 the engine calls slot zero
// with one entry pointer and continues only when the 32-bit result equals one.
// It borrows the visitor synchronously and never destroys it.
class PerkEntryVisitor final {
public:
    virtual std::int32_t Visit(BGSPerkEntry* entry) noexcept
    {
        try {
            if (entry != nullptr) {
                entries.push_back(entry);
                return 1;
            }
        } catch (...) {
            // Report allocation failures after returning from the engine.
        }
        failed = true;
        return 0;
    }

    std::vector<const BGSPerkEntry*> entries;
    bool failed = false;
};

}

namespace f4forge::actors::progression {

// Entry objects are opaque. Match their identities against the typed PERK arrays
// and copy only the owning form and index, preserving visit order and duplicates.
class PerkEntryList final {
public:
    explicit PerkEntryList(const RE::PerkEntryVisitor& visitor) : entries_(visitor.entries)
    {
        if (visitor.failed) {
            throw std::runtime_error("Could not collect all active perk entries.");
        }
        for (const auto* entry : entries_) {
            owners_.try_emplace(entry);
        }
        remaining_ = owners_.size();
    }

    bool Complete() const noexcept { return remaining_ == 0; }

    void Match(const RE::BGSPerkEntry* entry, std::uint32_t formId, std::uint32_t index)
    {
        const auto found = owners_.find(entry);
        if (found != owners_.end() && found->second.formId == 0 && formId != 0) {
            found->second = {formId, index};
            --remaining_;
        }
    }

    DataValue Snapshot(std::uint64_t generation) const
    {
        if (!Complete()) {
            throw std::runtime_error("An active perk entry has no loaded perk definition.");
        }
        auto result = DataValue::array();
        for (const auto* entry : entries_) {
            const auto& owner = owners_.at(entry);
            result.push_back({{"perkFormId", owner.formId}, {"session", generation}, {"index", owner.index}});
        }
        return result;
    }

private:
    struct Owner {
        std::uint32_t formId = 0;
        std::uint32_t index = 0;
    };

    const std::vector<const RE::BGSPerkEntry*>& entries_;
    std::unordered_map<const RE::BGSPerkEntry*, Owner> owners_;
    std::size_t remaining_ = 0;
};

}
