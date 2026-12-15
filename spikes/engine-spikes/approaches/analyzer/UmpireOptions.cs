using System.IO;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Umpire.Spike.Analyzer;

public sealed class UmpireOptions(AnalyzerConfigOptions options) {
    public string Root => Path.GetFullPath(Read("UmpireRoot"));

    public string Rules => Read("UmpireRules");

    string Read(string name) => options.TryGetValue($"build_property.{name}", out var value) ? value : "";
}
