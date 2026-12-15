#pragma once

#include "arguments.h"
#include <cmath>
#include <map>
#include <optional>
#include <stdexcept>
#include <string>

namespace f4forge::forms {

inline bool HasFormField(const DataValue& fields, const char* name)
{
    return fields.contains(name) && !fields.at(name).is_null();
}

inline std::string ReadFormTextField(const DataValue& fields, const char* name, std::size_t limit)
{
    const auto text = fields.at(name).get<std::string>();
    if (text.size() > limit || text.contains('\0')) {
        throw std::invalid_argument(std::string(name) + " is too long or contains a null character.");
    }
    return text;
}

inline std::optional<float> ReadFormNumberField(const DataValue& fields, const char* name)
{
    if (!HasFormField(fields, name)) {
        return std::nullopt;
    }
    const auto& field = fields.at(name);
    if (!field.is_number() || !std::isfinite(field.get<float>())) {
        throw std::invalid_argument(std::string(name) + " must be a finite number.");
    }
    return field.get<float>();
}

struct MiscItemFields {
    std::optional<std::string> name;
    std::optional<std::string> model;
    std::optional<float> weight;
    std::optional<std::int32_t> value;

    explicit MiscItemFields(const DataValue& fields) : weight(ReadFormNumberField(fields, "weight"))
    {
        if (weight && *weight < 0) {
            throw std::invalid_argument("Item weight cannot be negative.");
        }
        if (HasFormField(fields, "value")) {
            value = static_cast<std::int32_t>(ReadUnsigned(fields.at("value"), "value", INT32_MAX));
        }
        if (HasFormField(fields, "name")) {
            name = ReadFormTextField(fields, "name", 4096);
        }
        if (HasFormField(fields, "model")) {
            model = ReadFormTextField(fields, "model", 1024);
        }
    }
};

inline bool IsCreatedFormId(std::uint32_t id)
{
    return id > 0xFF000000 && id < UINT32_MAX;
}

struct FormDeclaration {
    std::string plugin;
    std::string id;
    std::string lifetime;
    std::uint32_t source = 0;
    std::uint32_t saved = 0;

    explicit FormDeclaration(const DataValue& args)
        : plugin(ReadFormTextField(args, "pluginId", 128)), id(ReadFormTextField(args, "id", 128)),
          lifetime(ReadFormTextField(args, "lifetime", 16))
    {
        if (plugin.empty() || plugin.contains(':') || id.find_first_not_of(" \t\r\n") == std::string::npos
            || !args.at("fields").is_object()) {
            throw std::invalid_argument("A plugin, a local ID and form fields are required.");
        }
        // TESForm::SetTemporary removes the lookup entry required by SDK handles.
        if (lifetime != "Session" && lifetime != "Persistent") {
            throw std::invalid_argument("Invalid form lifetime.");
        }
        if (HasFormField(args, "sourceId") != HasFormField(args, "sourceSession")) {
            throw std::invalid_argument("The source ID and session must be supplied together.");
        }
        if (HasFormField(args, "sourceId")) {
            source = RequiredFormId(args, "sourceId");
        }
        if (HasFormField(args, "savedFormId")) {
            saved = RequiredFormId(args, "savedFormId");
            if (lifetime != "Persistent" || !IsCreatedFormId(saved)) {
                throw std::invalid_argument("Invalid saved form identity.");
            }
        }
    }

    std::string Key() const
    {
        return plugin + ":" + id;
    }
};

// Use the engine's cursor as a hint only. Never advance it or consume its free list.
template<class Occupied>
std::uint32_t AvailableFormId(std::uint32_t saved, std::uint32_t cursor, Occupied occupied)
{
    if (saved != 0) {
        if (!IsCreatedFormId(saved) || occupied(saved)) {
            throw std::runtime_error("The saved form ID is unavailable.");
        }
        return saved;
    }
    auto candidate = IsCreatedFormId(cursor) ? cursor : 0xFF000001u;
    const auto start = candidate;
    do {
        if (!occupied(candidate)) {
            return candidate;
        }
        ++candidate;
        if (candidate == UINT32_MAX) {
            candidate = 0xFF000001u;
        }
    } while (candidate != start);
    throw std::runtime_error("No form IDs are available for registration.");
}

// Access is confined to the shared game thread. Only copied identity and declaration data survive a call.
class FormCreationRegistry final {
public:
    template<class Create>
    std::uint32_t GetOrCreate(std::uint64_t session, const FormDeclaration& request,
        const std::string& type, const DataValue& fields, Create create)
    {
        if (session_ != session) {
            entries_.clear();
            session_ = session;
        }
        const auto [entry, inserted] = entries_.try_emplace(request.Key(), type, request.lifetime, request.source, fields);
        auto& record = entry->second;
        if (!inserted) {
            if (record.runtimeId == 0 || record.type != type || record.lifetime != request.lifetime
                || record.source != request.source || record.fields != fields
                || (request.saved != 0 && record.runtimeId != request.saved)) {
                throw std::invalid_argument("The form ID already has a different or pending declaration.");
            }
            return record.runtimeId;
        }
        try {
            record.runtimeId = create();
            return record.runtimeId;
        } catch (...) {
            entries_.erase(entry);
            throw;
        }
    }

private:
    struct Entry {
        std::string type;
        std::string lifetime;
        std::uint32_t source;
        DataValue fields;
        std::uint32_t runtimeId = 0;
    };

    std::uint64_t session_ = 0;
    std::map<std::string, Entry> entries_;
};

}
