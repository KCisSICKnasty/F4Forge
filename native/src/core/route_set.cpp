#include "route_set.h"

namespace f4forge {

RouteSet::RouteSet(Channel& channel) : channel_(channel)
{
}

RouteSet::~RouteSet()
{
    for (const auto registration : registrations_) {
        channel_.Remove(registration);
    }
}

void RouteSet::Add(std::string name, Channel::Handler handler)
{
    // Reserve first so tracking cannot fail after the channel accepted the route.
    registrations_.reserve(registrations_.size() + 1);
    registrations_.push_back(channel_.Add(std::move(name), std::move(handler)));
}

}
