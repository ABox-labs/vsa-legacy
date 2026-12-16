using Umpire.Spike.Definition;

namespace Sample.Pack;

public sealed record Notes : Concept;

public sealed record Storage : Concept;

public sealed record Services : Concept {
    public override string NameEndsWith => "Service";
}

public sealed class SamplePack : Architecture {
    protected override void Rules(RuleBook rules) {
        rules.For<Storage>().Denies<Notes>();
        rules.For<Notes>().Denies<Storage>();
        rules.For<Storage>().Denies<Services>();
    }
}
