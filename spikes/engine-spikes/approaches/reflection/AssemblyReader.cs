using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Reflection;

public static class AssemblyReader {
    public static IReadOnlyList<TypeFact> Read(IReadOnlyList<string> assemblies, string root) {
        var resolver = new DefaultAssemblyResolver();
        foreach (var assembly in assemblies) resolver.AddSearchDirectory(Path.GetDirectoryName(assembly));
        var parameters = new ReaderParameters { AssemblyResolver = resolver };
        var definitions = assemblies.Select(assembly => AssemblyDefinition.ReadAssembly(assembly, parameters)).ToList();
        return [.. definitions.SelectMany(assembly => Read(assembly, root))
            .Concat(definitions.SelectMany(ReferencePaths.Read))
            .DistinctBy(fact => fact.Key)];
    }

    static IEnumerable<TypeFact> Read(AssemblyDefinition assembly, string root) {
        var sources = TypeSources.Of(assembly);
        return from type in assembly.MainModule.GetTypes()
            let key = TypeKey.Of(type)
            where sources.ContainsKey(key)
            let path = Path.GetRelativePath(root, sources[key]).Replace('\\', '/')
            select new TypeFact(key, type.Name.Split('`')[0], assembly.Name.Name, path, [.. BaseReader.Read(type)],
                [.. UseReader.Read(type).Where(used => used.Key != key).Select(used => new Use(used.Key, used.Assembly, path, 0))]);
    }
}
