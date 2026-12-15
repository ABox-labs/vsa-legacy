using Spike.Arch;

namespace Sample.Tests;

public sealed record Feature : Concept { public override string Folder => "Features"; }
public sealed record Slice : Concept { public override string Folder => "Slices"; }
public sealed record Domain : Concept;

public sealed class SampleDefinition : Definition {
    protected override void Define(Part root) {
        var feature = root.AddGroup<Feature>();
        feature.Add<Domain>();
        feature.AddGroup<Slice>();
    }

    protected override void Rules(RuleBook rules) {
        rules.For<Feature>().Denies<Feature>().InOther<Feature>();
        rules.For<Feature>().Uses<Domain>().InOther<Feature>();   // the last match wins: this loosens the rule above
        rules.For<Slice>().Denies<Slice>().InOther<Slice>();
        rules.For<Domain>().Must(t => t.Facts.Traits.IsSealed, "be sealed");
    }
}
