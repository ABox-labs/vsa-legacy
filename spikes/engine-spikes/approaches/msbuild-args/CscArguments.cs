using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Runner;

namespace Umpire.Spike.MsbuildArgs;

public static class CscArguments {
    static readonly string Entry = Path.Combine(AppContext.BaseDirectory, "msbuild", "UmpireArgs.proj");

    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Of(IReadOnlyList<string> projects) {
        var json = Dotnet.Run("msbuild", Entry, "-t:UmpireArgs", "-m", "-nologo", "-p:UmpireProjects=" + string.Join('|', projects), "-getItem:UmpireArg");
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("Items").GetProperty("UmpireArg").EnumerateArray()
            .GroupBy(item => item.GetProperty("Project").GetString()!)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)[.. group.Select(item => item.GetProperty("Identity").GetString()!)]);
    }
}
