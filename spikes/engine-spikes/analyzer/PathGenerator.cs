using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Analyzer;

[Generator]
public sealed class PathGenerator : IIncrementalGenerator {
    public const string Prefix = "Umpire.Path:";

    public void Initialize(IncrementalGeneratorInitializationContext context) {
        var root = context.AnalyzerConfigOptionsProvider.Select((options, _) => new UmpireOptions(options.GlobalOptions).Root);
        context.RegisterSourceOutput(context.CompilationProvider.Combine(root), (output, input) =>
            output.AddSource("UmpirePaths.g.cs", string.Concat(
                from fact in FactReader.Read([input.Left], input.Right)
                select $"[assembly: System.Reflection.AssemblyMetadata(\"{Prefix}{fact.Key}\", \"{fact.Path}\")]\n")));
    }
}
