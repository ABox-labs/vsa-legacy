using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Checking;

namespace Umpire.Spike.Analyzer;

public static class FindingReport {
    public static readonly DiagnosticDescriptor Descriptor = new("UMP001", "Architecture rule", "{0}", "Architecture", DiagnosticSeverity.Warning, true);

    public static Diagnostic Of(Finding finding, Compilation compilation, string root) {
        var tree = compilation.SyntaxTrees.First(t => Path.GetRelativePath(root, t.FilePath).Replace('\\', '/') == finding.Path);
        var line = tree.GetText().Lines[finding.Line - 1];
        return Diagnostic.Create(Descriptor, Location.Create(tree, line.Span), $"{finding.Type} {finding.Message}");
    }
}
