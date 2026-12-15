using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Spike.Arch;

// Input 1, the folder scan: one CSharpCompilation of the .cs files under the root folder, with no MSBuild.
// The references are the assemblies of the running process. Our code guesses the inputs of the compile.
public sealed class SourceFacts(string root, IReadOnlyList<string> globalUsings) : IFactSource {
    static readonly string[] IgnoredFolders = ["bin", "obj"];

    public FactsResult Read() => CompilationFacts.Read([Compile()], root);

    CSharpCompilation Compile() {
        var parse = new CSharpParseOptions(LanguageVersion.Latest);
        var files = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !Path.GetRelativePath(root, f).Replace('\\', '/').Split('/').Any(part => IgnoredFolders.Contains(part)));
        var trees = files.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse, f)).ToList();
        if (globalUsings.Count > 0)
            trees.Add(CSharpSyntaxTree.ParseText(string.Concat(globalUsings.Select(u => $"global using {u};\n")), parse, Path.Combine(root, "obj", "GlobalUsings.g.cs")));

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(dll => MetadataReference.CreateFromFile(dll));

        return CSharpCompilation.Create("Check", trees, references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
    }
}
