namespace Umpire.Hosts.Console;

using System.Text.Json.Nodes;
using Umpire.Kernels;
using Umpire.Messages.Contracts;

static class CommandLine {
    internal static string[] Options(string[] args) => [.. args.SkipWhile(IsWord)];

    internal static IReadOnlyList<string> Words(string[] args) => [.. args.TakeWhile(IsWord)];

    internal static Result<object> RequestOf(RequestCatalog? catalog, string[] args, HostArguments arguments) {
        var names = catalog?.Names ?? [];
        var words = Words(args);
        var candidates = words.Count switch {
            0 => names.Count == 1 ? [.. names] : [],
            1 => names.Where(n => n == words[0] || n.EndsWith("/" + words[0], StringComparison.Ordinal)).ToList(),
            _ => names.Where(n => n == $"{words[0]}/{words[1]}").ToList(),
        };
        if (candidates.Count == 1) {
            return catalog!.Bind(candidates[0], Values(arguments));
        }
        var listed = string.Join(", ", names.Select(n => n.Replace('/', ' ')).OrderBy(n => n, StringComparer.Ordinal));
        throw new InvalidOperationException(names.Count == 0
            ? "The console host found no request. Add a request and its handler, and give the app a kernel that registers a request catalog."
            : $"Name one request on the command line: {listed}.");
    }

    // Each option is a string node. The catalog options read numbers, enums and bools from a string,
    // so "--title 123" stays text and "--priority 2" becomes a number.
    internal static JsonObject Values(HostArguments arguments) {
        var values = new JsonObject();
        foreach (var pair in arguments.All) {
            values[pair.Key] = JsonValue.Create(pair.Value);
        }
        return values;
    }

    static bool IsWord(string arg) => !arg.StartsWith("-", StringComparison.Ordinal);
}
