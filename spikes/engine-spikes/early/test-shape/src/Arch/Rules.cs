namespace Spike.Arch;

// Line 0: the fact source does not know the line.
public sealed record Finding(string Type, string Path, int Line, string Message) {
    public override string ToString() => $"{Path}{(Line > 0 ? $"({Line})" : "")}: {Type}: {Message}";
}

// A rule is a record: its parameters are data, and it owns its check.
public interface IRule {
    string Description { get; }
    IEnumerable<Finding> Check(Architecture architecture);
}

// ---- Scopes of a use rule -------------------------------------------------

public abstract record Scope {
    public abstract bool Holds(BoundType from, BoundType to);
    public abstract string Text { get; }
}

public sealed record Anywhere : Scope {
    public override bool Holds(BoundType from, BoundType to) => true;
    public override string Text => "";
}

public sealed record InOther(Type Concept) : Scope {
    public override bool Holds(BoundType from, BoundType to) {
        var a = from.InstanceOf(Concept);
        var b = to.InstanceOf(Concept);
        return a is not null && b is not null && a != b;
    }
    public override string Text => $" in another {Concept.Name}";
}

// ---- Use rules: data, combined by one policy ("the last match wins") -------

public sealed record UseRule(Type From, Type To, Scope Scope, bool Allow) {
    public bool Matches(BoundType from, BoundType to) => from.Under(From) && to.Under(To) && Scope.Holds(from, to);
    public string Description => $"{From.Name} {(Allow ? "may use" : "must not use")} {To.Name}{Scope.Text}";
}

public sealed record UsePolicy(IReadOnlyList<UseRule> Rules) : IRule {
    public string Description => string.Join("\n", Rules.Select(r => r.Description));

    public IEnumerable<Finding> Check(Architecture architecture) {
        // One finding for each pair of types, at the first use.
        foreach (var from in architecture.Types)
        foreach (var use in from.Facts.Uses.DistinctBy(u => u.Target)) {
            if (architecture.Find(use.Target) is not { } to || to == from) continue;
            var acting = Rules.LastOrDefault(rule => rule.Matches(from, to));
            if (acting is { Allow: false })
                yield return new Finding(from.Name, use.Path, use.Line, $"uses {to.Name}: {acting.Description}");
        }
    }
}

// ---- Escape route: a predicate with a required description -----------------

public sealed record MustRule(Type Subject, Func<BoundType, bool> Test, string Text) : IRule {
    public string Description => $"{Subject.Name} must {Text}";

    public IEnumerable<Finding> Check(Architecture architecture) =>
        architecture.Types
            .Where(type => type.Under(Subject) && !Test(type))
            .Select(type => new Finding(type.Name, type.Facts.Path, type.Facts.Line, Description));
}

// ---- The statements ----------------------------------------------------------

public sealed class RuleBook {
    readonly List<UseRule> uses = [];
    readonly List<IRule> others = [];

    public Subject For<T>() where T : Concept => new(this, typeof(T));

    internal int AddUse(UseRule rule) { uses.Add(rule); return uses.Count - 1; }
    internal void ReplaceUse(int index, UseRule rule) => uses[index] = rule;
    internal void Add(IRule rule) => others.Add(rule);

    internal IReadOnlyList<IRule> Build() => [new UsePolicy(uses.ToArray()), .. others];

    public sealed class Subject(RuleBook book, Type from) {
        public UseStatement Denies<T>() where T : Concept => new(book, book.AddUse(new UseRule(from, typeof(T), new Anywhere(), false)));
        public UseStatement Uses<T>() where T : Concept => new(book, book.AddUse(new UseRule(from, typeof(T), new Anywhere(), true)));
        public void Must(Func<BoundType, bool> test, string text) => book.Add(new MustRule(from, test, text));
    }

    public sealed class UseStatement(RuleBook book, int index) {
        public void InOther<T>() where T : Concept => book.ReplaceUse(index, book.uses[index] with { Scope = new InOther(typeof(T)) });
    }
}
