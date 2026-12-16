using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Umpire.Spike.MsbuildArgs;

public static class ProjectCompiler {
    static readonly ConcurrentDictionary<string, PortableExecutableReference> References = new();

    public static Compilation Compile(string project, IReadOnlyList<string> arguments) {
        var parsed = CSharpCommandLineParser.Default.Parse(arguments, Path.GetDirectoryName(project)!, null);
        var trees = parsed.SourceFiles.Select(file => Parse(file.Path, parsed.ParseOptions));
        var references = parsed.MetadataReferences.Select(reference => Reference(reference.Reference, reference.Properties));
        return CSharpCompilation.Create(parsed.CompilationName, trees, references, parsed.CompilationOptions);
    }

    static MetadataReference Reference(string path, MetadataReferenceProperties properties) {
        var shared = References.GetOrAdd(path, file => MetadataReference.CreateFromFile(file));
        return properties.Equals(MetadataReferenceProperties.Assembly) ? shared : shared.WithProperties(properties);
    }

    static SyntaxTree Parse(string path, CSharpParseOptions options) {
        using var stream = File.OpenRead(path);
        return CSharpSyntaxTree.ParseText(SourceText.From(stream), options, path);
    }
}
