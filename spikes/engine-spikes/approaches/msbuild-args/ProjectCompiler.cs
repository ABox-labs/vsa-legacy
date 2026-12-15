using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Umpire.Spike.MsbuildArgs;

public static class ProjectCompiler {
    public static Compilation Compile(string project, IReadOnlyList<string> arguments) {
        var parsed = CSharpCommandLineParser.Default.Parse(arguments, Path.GetDirectoryName(project)!, null);
        var trees = parsed.SourceFiles.Select(file => Parse(file.Path, parsed.ParseOptions));
        var references = parsed.MetadataReferences.Select(reference => MetadataReference.CreateFromFile(reference.Reference, reference.Properties));
        return CSharpCompilation.Create(parsed.CompilationName, trees, references, parsed.CompilationOptions);
    }

    static SyntaxTree Parse(string path, CSharpParseOptions options) {
        using var stream = File.OpenRead(path);
        return CSharpSyntaxTree.ParseText(SourceText.From(stream), options, path);
    }
}
