using System.Net;
using System.Text;

namespace F4Forge.GeneratorApi;

internal static class MarkdownWriter
{
    internal static void Write(IReadOnlyList<ApiMethod> methods, string outputPath, string headerLinkPrefix,
        ApiEvents? events = null)
    {
        var previous = File.Exists(outputPath) ? File.ReadAllText(outputPath) : "";
        var checkedMethods = ReadCheckedMethods(previous);
        var document = new StringBuilder();
        document.AppendLine("# API");
        document.AppendLine();
        document.AppendLine("CommonLibF4 public methods and namespace functions visible through `RE/Fallout.h`.");
        document.AppendLine("This is a manual implementation checklist for F4Forge.");
        document.AppendLine("Check an entry when it is implemented; regenerating preserves checked entries with the same signature.");
        document.AppendLine("An unchecked entry has not been marked as implemented.");
        document.AppendLine("Expand a header to see its methods.");
        document.AppendLine();
        document.AppendLine($"Declarations: {methods.Count}.");
        if (events is not null)
        {
            document.AppendLine();
            document.AppendLine("Events: [CommonLibF4 event candidates](#commonlibf4-event-candidates) · [SDK events](#sdk-events).");
        }

        foreach (var header in methods.GroupBy(method => method.Header))
        {
            var headerName = $"RE/{header.Key}";
            document.AppendLine();
            document.AppendLine("<details>");
            document.AppendLine($"<summary><code>{WebUtility.HtmlEncode(headerName)}</code></summary>");
            document.AppendLine();
            document.AppendLine($"## [`{headerName}`]({headerLinkPrefix}{header.Key})");
            document.AppendLine();
            var primaryScope = PrimaryScope(headerName);
            foreach (var method in header)
            {
                var prefix = method.Scope == primaryScope ? "" : $"{method.Scope}::";
                var entry = $"`{prefix}{method.Name}` — `{method.Signature}`";
                var check = checkedMethods.Contains((headerName, entry)) ? "x" : " ";
                document.AppendLine($"- [{check}] {entry}");
            }
            document.AppendLine();
            document.AppendLine("</details>");
        }

        if (events is not null)
        {
            EventMarkdown.Append(document, events, previous, headerLinkPrefix);
        }

        var content = document.ToString().Replace("\r\n", "\n", StringComparison.Ordinal);
        if (previous == content)
        {
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var temporaryPath = $"{outputPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, content, new UTF8Encoding(false));
            File.Move(temporaryPath, outputPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static string PrimaryScope(string header)
    {
        return $"RE::{Path.GetFileNameWithoutExtension(header)}";
    }

    private static HashSet<(string Header, string Entry)> ReadCheckedMethods(string document)
    {
        const string headerStart = "## [`";
        var methods = new HashSet<(string Header, string Entry)>();
        var header = "";
        string? previousScope = null;
        foreach (var rawLine in document.Split('\n'))
        {
            var line = rawLine.TrimEnd();
            if (line == EventMarkdown.NativeHeading)
            {
                break;
            }
            if (line.StartsWith(headerStart, StringComparison.Ordinal))
            {
                var end = line.IndexOf('`', headerStart.Length);
                if (end < 0)
                {
                    throw new InvalidDataException($"Invalid API header: {line}");
                }
                header = line[headerStart.Length..end];
                previousScope = null;
                continue;
            }

            // Older checklists named each scope above its methods.
            if (line.StartsWith("### ", StringComparison.Ordinal))
            {
                line = line[4..];
            }
            if (line == "Global namespace" || (line.StartsWith('`') && line.EndsWith('`')))
            {
                previousScope = line == "Global namespace" ? "" : line.Trim('`');
            }
            else if (line.StartsWith("- [x] ", StringComparison.OrdinalIgnoreCase))
            {
                var entry = line[6..];
                if (previousScope is not null && previousScope != PrimaryScope(header))
                {
                    entry = entry.Insert(1, $"{previousScope}::");
                }
                methods.Add((header, entry));
            }
        }
        return methods;
    }
}
