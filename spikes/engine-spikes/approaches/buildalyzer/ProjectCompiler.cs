using System;
using System.IO;
using System.Linq;
using Buildalyzer;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.Spike.Buildalyzer;

public static class ProjectCompiler {
    public static CSharpCompilation Compile(IAnalyzerResult result) {
        var parse = new CSharpParseOptions(Language(result), DocumentationMode.None, SourceCodeKind.Regular, result.PreprocessorSymbols);
        var trees = result.SourceFiles.Select(file => CSharpSyntaxTree.ParseText(File.ReadAllText(file), parse, file));
        var references = result.References.Select(file => MetadataReference.CreateFromFile(file));
        var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: Nullable(result));
        return CSharpCompilation.Create(result.GetProperty("AssemblyName"), trees, references, options);
    }

    static LanguageVersion Language(IAnalyzerResult result) =>
        LanguageVersionFacts.TryParse(result.GetProperty("LangVersion"), out var version) ? version : LanguageVersion.Default;

    static NullableContextOptions Nullable(IAnalyzerResult result) =>
        Enum.TryParse<NullableContextOptions>(result.GetProperty("Nullable"), true, out var nullable) ? nullable : NullableContextOptions.Disable;
}
