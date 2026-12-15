using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;

namespace Umpire.Spike.Reflection;

public static class TypeKey {
    public static string Of(TypeReference type) => type.GetElementType().FullName.Replace('/', '+');

    public static string AssemblyOf(TypeReference type) => type.Scope switch {
        AssemblyNameReference reference => reference.Name,
        ModuleDefinition module => module.Assembly.Name.Name,
        _ => "",
    };

    public static IEnumerable<TypeReference> All(TypeReference? type) => type switch {
        null or GenericParameter => [],
        GenericInstanceType generic => [generic.ElementType, .. generic.GenericArguments.SelectMany(All)],
        TypeSpecification specification => All(specification.ElementType),
        _ => [type],
    };
}
