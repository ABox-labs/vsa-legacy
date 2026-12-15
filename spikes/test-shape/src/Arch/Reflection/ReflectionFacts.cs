using System.Reflection;

namespace Spike.Arch;

// Facts from the loaded DLLs: paths from the TypeSource attributes of the generator, uses from TypeReader (IL).
// No lines: the DLL has no line without a PDB.
public sealed class ReflectionFacts(params Assembly[] assemblies) : IFactSource {
    public FactsResult Read() {
        var types = new List<TypeFacts>();
        foreach (var assembly in assemblies)
        foreach (var group in TypeSources(assembly).GroupBy(s => s.Type)) {
            var type = assembly.GetType(group.Key);
            if (type is null) continue;
            var paths = group.Select(s => s.Path).ToList();
            var uses = TypeReader.Uses(type).Select(t => new Use(Name(t), paths[0], 0)).ToList();
            types.Add(new TypeFacts(group.Key, paths, 0, Traits(type), uses));
        }
        return new FactsResult(types, []);
    }

    static IEnumerable<(string Type, string Path)> TypeSources(Assembly assembly) =>
        assembly.GetCustomAttributesData()
            .Where(a => a.AttributeType.Name == "TypeSourceAttribute")
            .Select(a => ((string)a.ConstructorArguments[0].Value!, (string)a.ConstructorArguments[1].Value!));

    static string Name(Type type) => type.FullName ?? type.Name;

    static Traits Traits(Type type) {
        var isStatic = type.IsAbstract && type.IsSealed && type.IsClass;
        return new Traits(
            IsSealed: type.IsSealed && !isStatic && type.IsClass,
            IsAbstract: type.IsAbstract && !isStatic && type.IsClass,
            IsStatic: isStatic,
            IsRecord: type.GetMethod("<Clone>$") is not null,   // a record struct has no <Clone>$: a gap
            IsInterface: type.IsInterface,
            IsStruct: type.IsValueType && !type.IsEnum);
    }
}
