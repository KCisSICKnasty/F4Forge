#include "routes.h"
#include <algorithm>
#include <stdexcept>

namespace f4forge::forms {

DataValue DescribePage(const FormIds& ids, Page page, const DescribeForm& describe, std::uint64_t generation)
{
    auto items = DataValue::array();
    const auto end = page.offset < ids.size() ? std::min(ids.size(), page.offset + page.limit) : ids.size();
    for (auto index = page.offset; index < end; ++index) {
        auto description = describe(ids[index]);
        if (description.is_null()) {
            continue;
        }
        description["session"] = generation;
        items.push_back(std::move(description));
    }
    const DataValue next = end < ids.size() ? DataValue(end) : DataValue(nullptr);
    return {{"items", std::move(items)}, {"nextOffset", next}};
}

DataValue FormIdList(const FormIds& ids)
{
    auto list = DataValue::array();
    for (const auto id : ids) {
        list.push_back(id);
    }
    return list;
}

}
