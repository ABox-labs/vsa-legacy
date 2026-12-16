using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Umpire.Spike.Tool;

public sealed record ProjectInputs(IReadOnlyList<string> Arguments, IReadOnlyList<string> References, string Output);

public static class CscArguments {
    static readonly string Entry = Path.Combine(AppContext.BaseDirectory, "msbuild", "UmpireArgs.proj");

    public static IReadOnlyDictionary<string, ProjectInputs> Of(IReadOnlyList<string> projects) {
        var json = Dotnet.Run("msbuild", Entry, "-t:UmpireArgs", "-m", "-nologo", "-p:UmpireProjects=" + string.Join('|', projects), "-getItem:UmpireArg");
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("Items").GetProperty("UmpireArg").EnumerateArray()
            .GroupBy(item => item.GetProperty("Project").GetString()!)
            .ToDictionary(group => group.Key, group => new ProjectInputs(Of(group, "Argument"), Of(group, "Reference"), Of(group, "Output").Single()));
    }

    static IReadOnlyList<string> Of(IEnumerable<JsonElement> items, string kind) =>
        [.. items.Where(item => item.GetProperty("Kind").GetString() == kind).Select(item => item.GetProperty("Identity").GetString()!)];
}


public static class Dotnet {
    public static string Run(params string[] arguments) {
        using var process = Process.Start(new ProcessStartInfo("dotnet", arguments) { RedirectStandardOutput = true })!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"dotnet {string.Join(' ', arguments)}\n{output}");
        return output;
    }
}
