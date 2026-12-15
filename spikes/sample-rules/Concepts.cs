using SampleApp.Storage;
using Umpire.Spike.Definition;

namespace SampleRules;

public sealed record Notes : Concept;

public sealed record Storage : Concept;

public sealed record Stores : Concept {
    public override IReadOnlyList<Type> OfTypes => [typeof(IStore<>)];
}

public sealed record Services : Concept {
    public override string NameEndsWith => "Service";
}
