using System.Reflection;
using F4Forge.Net.Operations;
using F4Forge.Net.Serialization;

namespace F4Forge.Net.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void ConcreteOperationsBelongToExactlyOneContractAndNamespace()
    {
        var operations = typeof(IOperation).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(IOperation).IsAssignableFrom(type));

        foreach (var operation in operations)
        {
            var contract = Assert.Single(operation.GetInterfaces(), type =>
                type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(ICommand<>)
                    || type.GetGenericTypeDefinition() == typeof(IQuery<>)));
            var suffix = contract.GetGenericTypeDefinition() == typeof(IQuery<>) ? ".Queries" : ".Commands";
            Assert.EndsWith(suffix, operation.Namespace, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void GameContractsAreIndependentOfJsonAndNativeTransport()
    {
        var types = typeof(IOperation).Assembly.GetTypes().Where(type =>
            type.Namespace?.StartsWith("F4Forge.Configuration", StringComparison.Ordinal) == true
            || (type.IsVisible && type.Namespace != typeof(IDataSerializer).Namespace));

        foreach (var type in types)
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance |
                BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                CheckType(method.ReturnType);
                foreach (var parameter in method.GetParameters())
                {
                    CheckType(parameter.ParameterType);
                }
            }
            if (type.Namespace?.StartsWith("F4Forge.Configuration", StringComparison.Ordinal) == true)
            {
                foreach (var constructor in type.GetConstructors(BindingFlags.Instance |
                    BindingFlags.Public | BindingFlags.NonPublic))
                {
                    foreach (var parameter in constructor.GetParameters())
                    {
                        CheckType(parameter.ParameterType);
                    }
                }
            }
        }
    }

    private static void CheckType(Type type)
    {
        Assert.NotEqual("System.Text.Json", type.Namespace);
        Assert.NotEqual("F4Forge.Net.Interop.NativeChannel", type.FullName);
        if (type.GetElementType() is { } element)
        {
            CheckType(element);
        }
        foreach (var argument in type.GetGenericArguments())
        {
            CheckType(argument);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DynamicValuesRoundTripWithoutJsonTypes(bool hotReload)
    {
        var serializer = new JsonDataSerializer();
        if (hotReload)
        {
            serializer.EnableHotReload();
        }
        var encoded = serializer.Serialize(new { label = "Ω", items = new object?[] { null, 42, true, ulong.MaxValue } });
        var value = serializer.Deserialize<DataValue>(encoded);
        var copy = serializer.Deserialize<DataValue>(serializer.Serialize(value));
        Assert.Equal("Ω", copy["label"].GetString());
        Assert.Null(copy["items"][0].Value);
        Assert.Equal(42, copy["items"][1].GetInt32());
        Assert.Equal(true, copy["items"][2].Value);
        Assert.Equal(ulong.MaxValue, copy["items"][3].Value);
        Assert.Throws<OverflowException>(() => copy["items"][3].GetInt32());
    }
}
