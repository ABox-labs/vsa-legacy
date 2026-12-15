using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Reflection;

public static class ReferencePaths {
    const string Prefix = "Umpire.Path:";

    public static IEnumerable<TypeFact> Read(AssemblyDefinition assembly) =>
        from reference in assembly.MainModule.AssemblyReferences
        let resolved = Resolve(assembly, reference)
        where resolved is not null
        from attribute in resolved.CustomAttributes
        where attribute.AttributeType.Name == "AssemblyMetadataAttribute"
        let key = attribute.ConstructorArguments[0].Value as string
        where key is not null && key.StartsWith(Prefix)
        let type = resolved.MainModule.GetType(key.Substring(Prefix.Length).Replace('+', '/'))
        where type is not null
        select new TypeFact(TypeKey.Of(type), type.Name.Split('`')[0], resolved.Name.Name,
            (string)attribute.ConstructorArguments[1].Value, [.. BaseReader.Read(type)], []);

    static AssemblyDefinition? Resolve(AssemblyDefinition assembly, AssemblyNameReference reference) {
        try { return assembly.MainModule.AssemblyResolver.Resolve(reference); }
        catch (AssemblyResolutionException) { return null; }
    }
}
