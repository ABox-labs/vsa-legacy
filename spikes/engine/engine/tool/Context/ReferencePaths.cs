using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Tool;

public static class ReferencePaths {
    const string Prefix = "Umpire.Path:";

    public static IEnumerable<(string Key, string Path)> Read(Compilation compilation) =>
        from assembly in compilation.SourceModule.ReferencedAssemblySymbols
        from attribute in assembly.GetAttributes()
        where attribute.AttributeClass?.Name == "AssemblyMetadataAttribute"
        let key = attribute.ConstructorArguments[0].Value as string
        where key is not null && key.StartsWith(Prefix)
        select (key.Substring(Prefix.Length), (string)attribute.ConstructorArguments[1].Value!);
}
