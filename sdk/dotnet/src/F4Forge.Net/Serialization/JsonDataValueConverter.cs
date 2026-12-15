using System.Text.Json.Serialization;
using System.Text.Json;

namespace F4Forge.Net.Serialization;

internal sealed class JsonDataValueConverter : JsonConverter<DataValue>
{
    public override DataValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return Copy(document.RootElement);
    }

    private static DataValue Copy(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Null => default,
            JsonValueKind.True or JsonValueKind.False => new(element.GetBoolean()),
            JsonValueKind.String => new(element.GetString()),
            JsonValueKind.Number when element.TryGetInt64(out var integer) => new(integer),
            JsonValueKind.Number when element.TryGetUInt64(out var unsigned) => new(unsigned),
            JsonValueKind.Number => new(element.GetDouble()),
            JsonValueKind.Array => new(element.EnumerateArray().Select(Copy).ToArray()),
            JsonValueKind.Object => new(element.EnumerateObject().ToDictionary(
                property => property.Name, property => Copy(property.Value), StringComparer.Ordinal)),
            _ => throw new JsonException("Unsupported dynamic value.")
        };
    }

    public override void Write(Utf8JsonWriter writer, DataValue value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Value, options);
    }
}
