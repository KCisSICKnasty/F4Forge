namespace F4Forge.GeneratorApi;

internal static class GeneratorTests
{
    internal static void Run(string root)
    {
        var fixtureDirectory = Path.Combine(root, "sdk/dotnet/src/F4Forge.GeneratorApi/fixtures");
        var methods = Program.ReadMethods(Path.Combine(fixtureDirectory, "ApiFixture.h"),
            ["-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc"], fixtureDirectory);

        Require(methods.Count(method => method.Scope == "RE::Example" && method.Name == "Overload") == 2,
            "Overloads must be documented separately.");
        Require(methods.Any(method => method.Scope == "RE::Example" && method.Name == "Lookup"
            && method.Signature == "static Example *(int)"), "Static methods must retain their signatures.");
        Require(methods.Any(method => method.Name == "Evaluate" && method.Signature == "virtual bool () const"),
            "Virtual declarations must be documented.");
        Require(methods.Any(method => method.Name == "Identity" && method.Signature == "template: T (T)"),
            "Public templates must be documented.");
        Require(methods.Any(method => method.Scope == "RE::Box<T>" && method.Name == "Read"),
            "Methods in class templates must be documented.");
        Require(methods.Single(method => method.Name == "FreeFunction").Scope == "RE",
            "Repeated namespace declarations must be listed once.");
        Require(methods.All(method => method.Name is not ("HiddenMethod" or "ProtectedMethod" or "Field")),
            "Non-public methods and fields must not appear in the method list.");

        var output = Path.Combine(root, "build/api/self-test/api.md");
        MarkdownWriter.Write(methods, output, "../headers/");
        var original = File.ReadAllText(output);
        const string heading = "## [`RE/ApiFixture.h`](../headers/ApiFixture.h)";
        Require(original.Contains(heading + "\n\n- [ ]", StringComparison.Ordinal)
            && !original.Contains("\n### ", StringComparison.Ordinal)
            && !original.Contains("\n`RE::", StringComparison.Ordinal),
            "The linked header must be followed by one uninterrupted method list.");
        var timestamp = File.GetLastWriteTimeUtc(output);
        MarkdownWriter.Write(methods, output, "../headers/");
        Require(File.ReadAllText(output) == original && File.GetLastWriteTimeUtc(output) == timestamp,
            "Unchanged input must not rewrite the Markdown file.");

        const string uncheckedMethod = "- [ ] `RE::Example::Overload` — `int (int) const`";
        const string checkedMethod = "- [x] `RE::Example::Overload` — `int (int) const`";
        var marked = original.Replace(uncheckedMethod, checkedMethod, StringComparison.Ordinal);
        foreach (var label in new[] { "### `RE::Example`", "`RE::Example`" })
        {
            File.WriteAllText(output, $"{heading}\n\n{label}\n\n- [x] `Overload` — `int (int) const`\n");
            MarkdownWriter.Write(methods, output, "../headers/");
            Require(File.ReadAllText(output) == marked, "Removing scope labels must preserve checked overloads.");
        }
        MarkdownWriter.Write(methods, output, "../headers/");
        Require(File.ReadAllText(output) == marked && marked.Contains(checkedMethod, StringComparison.Ordinal),
            "Regenerating must preserve a checked overload.");
        File.WriteAllText(output, original);
        CheckSharedHeader(root);
        Console.WriteLine("API generator tests passed.");
    }

    private static void CheckSharedHeader(string root)
    {
        var output = Path.Combine(root, "build/api/self-test/shared.md");
        ApiMethod[] methods =
        [
            new("A/Actor.h", "RE::Actor", "Read", "int ()"),
            new("A/Actor.h", "RE::Actor::State", "Read", "int ()"),
            new("B/Book.h", "RE::Book", "Read", "int ()")
        ];
        File.WriteAllText(output, """
            ## [`RE/A/Actor.h`](Actor.h)

            `RE::Actor::State`

            - [x] `Read` — `int ()`
            """);
        MarkdownWriter.Write(methods, output, "../headers/");
        MarkdownWriter.Write(methods, output, "../headers/");
        var entries = File.ReadLines(output).Where(line => line.StartsWith("- [", StringComparison.Ordinal));
        Require(entries.SequenceEqual(["- [ ] `Read` — `int ()`", "- [x] `RE::Actor::State::Read` — `int ()`",
            "- [ ] `Read` — `int ()`"]), "A check must stay with the correct header and declaring type.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
