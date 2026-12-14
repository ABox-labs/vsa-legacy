namespace Spike.Arch;

// A name for a part. Data only.
public abstract record Concept {
    public virtual string? Folder => null;
}

// One node of the part tree: a template, with no types.
public sealed class Part {
    readonly List<Part> children = [];

    internal Part(Type? concept, string folder, bool isGroup, Part? parent) {
        Concept = concept;
        Folder = folder;
        IsGroup = isGroup;
        Parent = parent;
    }

    public Type? Concept { get; }
    public string Folder { get; }
    public bool IsGroup { get; }
    public Part? Parent { get; }
    public IReadOnlyList<Part> Children => children;

    public Part Add<T>() where T : Concept, new() => Child(typeof(T), new T().Folder ?? typeof(T).Name, false);
    public Part AddGroup<T>() where T : Concept, new() => Child(typeof(T), new T().Folder ?? typeof(T).Name, true);

    Part Child(Type concept, string folder, bool isGroup) {
        var part = new Part(concept, folder, isGroup, this);
        children.Add(part);
        return part;
    }

    public IEnumerable<Part> Chain() {
        for (var part = this; part is not null; part = part.Parent) yield return part;
    }

    public override string ToString() =>
        string.Join("/", Chain().Reverse().Skip(1).Select(p => p.IsGroup ? $"{p.Folder}/{{{p.Concept!.Name}}}" : p.Folder));
}

// The root of one check. Define builds the part tree, Rules builds the rule records.
public abstract class Definition {
    Part? root;
    IReadOnlyList<IRule>? rules;

    protected abstract void Define(Part root);
    protected abstract void Rules(RuleBook rules);

    public Part Root => Build().root;
    public IReadOnlyList<IRule> RuleList => Build().rules;

    (Part root, IReadOnlyList<IRule> rules) Build() {
        if (root is null || rules is null) {
            root = new Part(null, "", false, null);
            Define(root);
            var book = new RuleBook();
            Rules(book);
            rules = book.Build();
        }
        return (root, rules);
    }
}
