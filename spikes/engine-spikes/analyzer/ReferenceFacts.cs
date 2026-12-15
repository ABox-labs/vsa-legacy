using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Analyzer;

public static class ReferenceFacts {
    public static IEnumerable<TypeFact> Read(Compilation compilation) =>
        from assembly in compilation.SourceModule.ReferencedAssemblySymbols
        from attribute in assembly.GetAttributes()
        where attribute.AttributeClass?.Name == "AssemblyMetadataAttribute"
        let key = attribute.ConstructorArguments[0].Value as string
        where key is not null && key.StartsWith(PathGenerator.Prefix)
        let symbol = assembly.GetTypeByMetadataName(key.Substring(PathGenerator.Prefix.Length))
        where symbol is not null
        select new TypeFact(TypeKey.Of(symbol), symbol.Name, symbol.ContainingAssembly.Name, (string)attribute.ConstructorArguments[1].Value!, Bases(symbol), []);

    static IReadOnlyList<string> Bases(INamedTypeSymbol symbol) {
        var bases = new List<string>();
        for (var type = symbol.BaseType; type is not null; type = type.BaseType) bases.Add(TypeKey.Of(type.OriginalDefinition));
        bases.AddRange(symbol.AllInterfaces.Select(i => TypeKey.Of(i.OriginalDefinition)));
        return bases;
    }
}
