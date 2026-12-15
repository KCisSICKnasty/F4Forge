#pragma once

#include "saved_declarations.h"
#include "routes.h"
#include <atomic>
#include <memory>

namespace f4forge::forms {

class FormPersistence final : public std::enable_shared_from_this<FormPersistence> {
public:
    FormPersistence(Channel& channel, std::shared_ptr<FormCreationRegistry> registry);
    ~FormPersistence();
    void Start();
    void Add(std::string signature, std::string route, Channel::Handler create);

private:
    void Record(const std::string& type, const DataValue& args, std::uint32_t id);
    void Store(const ArchivedForm& record);
    FormRecords Read();
    std::uint32_t Resolve(std::uint32_t id);
    void ScheduleRestore();
    void Restore();
    void Capture(std::uint32_t itemId, std::uint32_t ownerId);
    void CaptureAll();
    void RestoreInventory(const ArchivedForm& record);
    void SelectSession();
    void Watch(std::string event, EventChannel::Handler handler);

    Channel& channel_;
    RouteSet routes_;
    std::shared_ptr<FormCreationRegistry> registry_;
    std::shared_ptr<const IDataSerializer> serializer_;
    std::vector<std::uint64_t> subscriptions_;
    std::map<std::string, Channel::Handler> factories_;
    std::atomic<std::uint64_t> generation_ = 0;
    std::atomic<bool> pending_ = false;
    // Only the game thread may access the current world's records.
    std::uint64_t session_ = 0;
    FormRecords records_;
};

}
