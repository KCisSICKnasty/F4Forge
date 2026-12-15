#pragma once

#include "saved_declarations.h"
#include <vector>

namespace RE {
class TESBoundObject;
}

namespace f4forge::forms {

struct FormType {
    std::string signature;
    std::string route;
    DataValue (*create)(FormCreationRegistry&, const DataValue&);
    ArchiveRules archive{};
    DataValue (*capture)(const ArchivedForm&) = nullptr;
    bool (*matches)(const ArchivedForm&) = nullptr;
    void (*restore)(const ArchivedForm&, const FormRecords&) = nullptr;
    RE::TESBoundObject* (*inventoryItem)(std::uint32_t) = nullptr;
};

// Static registrations only describe the type. Each host owns its live handlers and records.
class FormTypeRegistration final {
public:
    explicit FormTypeRegistration(FormType type)
    {
        Types().push_back(std::move(type));
    }

    static const std::vector<FormType>& All()
    {
        return Types();
    }

private:
    static std::vector<FormType>& Types()
    {
        static std::vector<FormType> types;
        return types;
    }
};

}
