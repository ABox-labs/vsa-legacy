using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;

namespace Umpire.Spike.Reflection;

public static class TypeKey {
    public static string Of(TypeReference type) => type.GetElementType().FullName.Replace('/', '+');

    public static IEnumerable<string> All(TypeReference? type) => type switch {
        null or GenericParameter => [],
        GenericInstanceType generic => [Of(generic), .. generic.GenericArguments.SelectMany(All)],
        TypeSpecification specification => All(specification.ElementType),
        _ => [Of(type)],
    };
}
