using System.Reflection;

namespace Spike.Arch;

// One instance of a group part, for example Feature "Notes".
public sealed record Instance(Part Part, string Name);

// A type of the app, bound to its part. Memory only.
public sealed record BoundType(Type Type, string Path, Part Part, IReadOnlyList<Instance> Instances, IReadOnlySet<Type> Uses) {
    public bool Under(Type concept) => Part.Chain().Any(p => p.Concept is not null && concept.IsAssignableFrom(p.Concept));

    public Instance? InstanceOf(Type concept) =>
        Instances.LastOrDefault(i => concept.IsAssignableFrom(i.Part.Concept!));

    public override string ToString() => $"{Type.Name} → {Part}";
}

public sealed class Architecture {
    readonly Dictionary<Type, BoundType> byType;

    Architecture(IReadOnlyList<BoundType> types) {
        Types = types;
        byType = types.ToDictionary(t => t.Type);
    }

    public IReadOnlyList<BoundType> Types { get; }
    public BoundType? Find(Type type) => byType.GetValueOrDefault(type);

    // Bind: read the paths from the generator attributes, match them to the part tree.
    public static Architecture Bind(Part root, IEnumerable<Assembly> assemblies) {
        var bound = new List<BoundType>();
        foreach (var assembly in assemblies) {
            foreach (var (typeName, path) in TypeSources(assembly)) {
                var type = assembly.GetType(typeName);
                if (type is null) continue;
                var (part, instances) = Match(root, path);
                if (part == root) continue;   // in no part folder
                bound.Add(new BoundType(type, path, part, instances, TypeReader.Uses(type)));
            }
        }
        // A partial type has one entry for each file. The spike keeps the first.
        return new Architecture(bound.DistinctBy(b => b.Type).ToList());
    }

    static IEnumerable<(string Type, string Path)> TypeSources(Assembly assembly) =>
        assembly.GetCustomAttributesData()
            .Where(a => a.AttributeType.Name == "TypeSourceAttribute")
            .Select(a => ((string)a.ConstructorArguments[0].Value!, (string)a.ConstructorArguments[1].Value!));

    // The deepest part that matches the folders of the path. A group takes one more folder: the instance name.
    static (Part, IReadOnlyList<Instance>) Match(Part root, string path) {
        var folders = path.Split('/')[..^1];
        var part = root;
        var instances = new List<Instance>();
        var i = 0;
        while (i < folders.Length) {
            var next = part.Children.FirstOrDefault(c => c.Folder == folders[i]);
            if (next is null) break;
            if (next.IsGroup) {
                if (i + 1 >= folders.Length) break;
                instances.Add(new Instance(next, folders[i + 1]));
                i += 2;
            } else {
                i += 1;
            }
            part = next;
        }
        return (part, instances);
    }
}
