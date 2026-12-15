using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mono.Cecil;

namespace Umpire.Spike.Reflection;

public static class TypeSources {
    public static IReadOnlyDictionary<string, string> Of(AssemblyDefinition assembly) =>
        assembly.CustomAttributes
            .Where(attribute => attribute.AttributeType.FullName == typeof(AssemblyMetadataAttribute).FullName)
            .Select(attribute => (Key: (string)attribute.ConstructorArguments[0].Value, Path: (string)attribute.ConstructorArguments[1].Value))
            .DistinctBy(source => source.Key)
            .ToDictionary(source => source.Key, source => source.Path);
}
