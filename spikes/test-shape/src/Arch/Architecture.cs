namespace Spike.Arch;

// One instance of a group part, for example Feature "Notes".
public sealed record Instance(Part Part, string Name);

// A type of the app, bound to its part. Memory only.
public sealed record BoundType(TypeFacts Facts, Part Part, IReadOnlyList<Instance> Instances) {
    public string Name => Facts.Name;

    public bool Under(Type concept) => Part.Chain().Any(p => p.Concept is not null && concept.IsAssignableFrom(p.Concept));

    public Instance? InstanceOf(Type concept) =>
        Instances.LastOrDefault(i => concept.IsAssignableFrom(i.Part.Concept!));

    public override string ToString() => $"{Name[(Name.LastIndexOf('.') + 1)..]} → {Part}";
}

public sealed class Architecture {
    readonly Dictionary<string, BoundType> byName;

    Architecture(IReadOnlyList<BoundType> types) {
        Types = types;
        byName = types.ToDictionary(t => t.Name);
    }

    public IReadOnlyList<BoundType> Types { get; }
    public BoundType? Find(string name) => byName.GetValueOrDefault(name);

    // Bind: match the path of each type to the part tree. A type in no part folder has no part.
    public static Architecture Bind(Part root, IEnumerable<TypeFacts> types) {
        var bound = new List<BoundType>();
        foreach (var type in types) {
            var (part, instances) = Match(root, type.Path);
            if (part != root) bound.Add(new BoundType(type, part, instances));
        }
        return new Architecture(bound);
    }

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
