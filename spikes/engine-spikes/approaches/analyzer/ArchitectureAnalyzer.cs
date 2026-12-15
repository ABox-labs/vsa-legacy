using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Analyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ArchitectureAnalyzer : DiagnosticAnalyzer {
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [FindingReport.Descriptor];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationAction(Check);
    }

    static void Check(CompilationAnalysisContext context) {
        var options = new UmpireOptions(context.Options.AnalyzerConfigOptionsProvider.GlobalOptions);
        TypeFact[] facts = [.. FactReader.Read([context.Compilation], options.Root), .. ReferenceFacts.Read(context.Compilation)];
        var findings = Checker.Check(RulesLoader.Load(options.Rules), new Bindings(facts));
        foreach (var finding in findings) context.ReportDiagnostic(FindingReport.Of(finding, context.Compilation, options.Root));
    }
}
