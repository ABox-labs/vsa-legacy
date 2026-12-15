using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Roslyn;

public static class ReferencePaths {
    public const string Prefix = "Umpire.Path:";

    public static IEnumerable<TypeFact> Read(Compilation compilation) =>
        from assembly in compilation.SourceModule.ReferencedAssemblySymbols
        from attribute in assembly.GetAttributes()
        where attribute.AttributeClass?.Name == "AssemblyMetadataAttribute"
        let key = attribute.ConstructorArguments[0].Value as string
        where key is not null && key.StartsWith(Prefix)
        let symbol = assembly.GetTypeByMetadataName(key.Substring(Prefix.Length))
        where symbol is not null
        select new TypeFact(TypeKey.Of(symbol), symbol.Name, assembly.Name, (string)attribute.ConstructorArguments[1].Value!, FactReader.Bases(symbol), []);
}
