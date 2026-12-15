using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;

namespace Umpire.Spike.Reflection;

public static class BaseReader {
    public static IEnumerable<string> Read(TypeDefinition type) => Parents(type).Distinct();

    static IEnumerable<string> Parents(TypeDefinition? type) =>
        type is null ? [] :
        from parent in type.Interfaces.Select(i => i.InterfaceType).Prepend(type.BaseType).OfType<TypeReference>()
        from key in Parents(parent.Resolve()).Prepend(TypeKey.Of(parent))
        select key;
}
