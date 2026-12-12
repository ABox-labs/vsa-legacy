using Tests.Apps;
using Tests.Shared;

namespace EngineCore.Tests;

using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UmpireEngine;

sealed class ProjectFolder : IDisposable {
    const string ConfigFile = ".umpireconfig";
    const string AnalyzerFailure = "AD0001";

    static readonly MetadataReference[] references = [.. Compilations.References(Compilations.PlatformFiles()
        .Append(typeof(Umpire.Kernels.Module).Assembly.Location)
        .Append(typeof(Microsoft.Extensions.DependencyInjection.IServiceCollection).Assembly.Location))];

    ProjectFolder(string block) {
        Root = block;
        Write("global.json", "{}");
    }

    public string Root { get; }

    public static ProjectFolder Create() => new(TempFolder.Create());

    public string Write(string relativePath, string text) {
        var path = Path.Combine(Root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        return path;
    }

    public void Compile(string assemblyName, params string[] sources) {
        var config = Path.Combine(Root, ConfigFile);
        if (!File.Exists(config)) {
            File.WriteAllText(config, "");
        }
        var trees = sources.Select(path => CSharpSyntaxTree.ParseText(
            SourceText.From(File.ReadAllText(path), Encoding.UTF8, SourceHashAlgorithm.Sha256), new CSharpParseOptions(LanguageVersion.Latest), path));
        var compilation = CSharpCompilation.Create(assemblyName, trees, references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        var options = new AnalyzerOptions([new ConfigText(config)], new SaveFactsOptions());
        var failures = compilation.WithAnalyzers([new EngineAnalyzer()], options)
            .GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult().Where(d => d.Id == AnalyzerFailure);
        if (errors.Concat(failures).ToList() is { Count: > 0 } problems) {
            throw new InvalidOperationException(string.Join(Environment.NewLine, problems));
        }
    }

    public void Dispose() => TempFolder.Delete(Root);

    sealed class ConfigText(string path) : AdditionalText {
        public override string Path { get; } = path;

        public override SourceText GetText(CancellationToken cancellationToken = default) => SourceText.From(File.ReadAllText(Path));
    }

    sealed class SaveFactsOptions : AnalyzerConfigOptionsProvider {
        public override AnalyzerConfigOptions GlobalOptions { get; } = new SaveFacts();

        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => GlobalOptions;

        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => GlobalOptions;
    }

    sealed class SaveFacts : AnalyzerConfigOptions {
        const string SaveProperty = "build_property.UmpireSaveFacts";

        public override bool TryGetValue(string key, out string value) {
            value = key == SaveProperty ? "true" : "";
            return key == SaveProperty;
        }
    }
}
