#include "../create_record.h"

namespace f4forge::forms {
namespace {

void Apply(RE::BGSKeyword& keyword, RE::BGSKeyword* source, const DataValue&)
{
    if (source != nullptr) {
        RecordData::Copy(keyword, *source);
    }
}

const FormTypeRegistration registration({
    .signature = "KYWD",
    .route = "forms.create_kywd",
    .create = Create<RE::BGSKeyword, Apply, true>
});

}
}
