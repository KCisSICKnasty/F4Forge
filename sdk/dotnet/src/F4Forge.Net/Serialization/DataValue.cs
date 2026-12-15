namespace F4Forge.Net.Serialization;

/// <summary>A copied dynamic value containing a scalar, null, an array or a named set of fields.</summary>
public readonly record struct DataValue(object? Value)
{
    /// <summary>Reads an array element.</summary>
    public DataValue this[int index] => Value is IReadOnlyList<DataValue> items
        ? items[index]
        : throw new InvalidOperationException("Expected an array.");

    /// <summary>Reads a named object field.</summary>
    public DataValue this[string name] => Value is IReadOnlyDictionary<string, DataValue> fields
        ? fields[name]
        : throw new InvalidOperationException("Expected an object.");

    /// <summary>Reads a string or null.</summary>
    public string? GetString() => Value switch
    {
        null => null,
        string text => text,
        _ => throw new InvalidOperationException("Expected a string.")
    };

    /// <summary>Reads a signed 32-bit integer without rounding.</summary>
    public int GetInt32() => Value switch
    {
        int number => number,
        long number => checked((int)number),
        uint number => checked((int)number),
        ulong number => checked((int)number),
        _ => throw new InvalidOperationException("Expected an integer.")
    };
}
