#pragma once

#include "channel.h"
#include <vector>

namespace f4forge {

// Owns a group of channel registrations and removes all of them together.
class RouteSet final {
public:
    explicit RouteSet(Channel& channel);
    ~RouteSet();
    RouteSet(const RouteSet&) = delete;
    RouteSet& operator=(const RouteSet&) = delete;

    void Add(std::string name, Channel::Handler handler);

private:
    Channel& channel_;
    std::vector<std::uint64_t> registrations_;
};

}
