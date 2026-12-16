using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Umpire.Spike.Tool;

public sealed record UmpireConfig(string Root, string Architecture) {
    const string File = ".umpireconfig";

    public static UmpireConfig Find(string folder) {
        for (var current = Path.GetFullPath(folder); current is not null; current = Path.GetDirectoryName(current)) {
            var path = Path.Combine(current, File);
            if (System.IO.File.Exists(path)) return new UmpireConfig(current, Key(path));
        }
        throw new InvalidOperationException($"No {File} at or above {folder}");
    }

    static string Key(string path) {
        var match = Regex.Match(System.IO.File.ReadAllText(path), "^umpire\\.architecture\\s*=\\s*\"([^\"]+)\"", RegexOptions.Multiline);
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException($"{path} has no umpire.architecture");
    }
}
