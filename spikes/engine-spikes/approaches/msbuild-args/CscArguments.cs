using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Runner;

namespace Umpire.Spike.MsbuildArgs;

public sealed record ProjectInputs(IReadOnlyList<string> Arguments, IReadOnlyList<string> References);

public static class CscArguments {
    static readonly string Entry = Path.Combine(AppContext.BaseDirectory, "msbuild", "UmpireArgs.proj");

    public static IReadOnlyDictionary<string, ProjectInputs> Of(IReadOnlyList<string> projects, bool build = false) {
        var json = Dotnet.Run("msbuild", Entry, "-t:UmpireArgs", "-m", "-nologo", "-p:UmpireBuild=" + build.ToString().ToLowerInvariant(),
            "-p:UmpireProjects=" + string.Join('|', projects), "-getItem:UmpireArg");
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("Items").GetProperty("UmpireArg").EnumerateArray()
            .GroupBy(item => item.GetProperty("Project").GetString()!)
            .ToDictionary(group => group.Key, group => new ProjectInputs(Of(group, "Argument"), Of(group, "Reference")));
    }

    static IReadOnlyList<string> Of(IEnumerable<JsonElement> items, string kind) =>
        [.. items.Where(item => item.GetProperty("Kind").GetString() == kind).Select(item => item.GetProperty("Identity").GetString()!)];
}
