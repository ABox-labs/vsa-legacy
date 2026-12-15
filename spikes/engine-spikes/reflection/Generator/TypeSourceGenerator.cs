using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Umpire.Spike.Generator;

[Generator]
public sealed class TypeSourceGenerator : IIncrementalGenerator {
    public void Initialize(IncrementalGeneratorInitializationContext context) {
        var sources = context.SyntaxProvider.CreateSyntaxProvider(
            static (node, _) => node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax,
            static (syntax, _) => TypeSource.Line((INamedTypeSymbol)syntax.SemanticModel.GetDeclaredSymbol(syntax.Node)!, syntax.Node.SyntaxTree.FilePath));
        context.RegisterSourceOutput(sources.Collect(),
            static (output, lines) => output.AddSource("TypeSources.g.cs", string.Concat(lines.Distinct())));
    }
}
