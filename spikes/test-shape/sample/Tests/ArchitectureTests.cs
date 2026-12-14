using Spike.Arch;

namespace Sample.Tests;

public sealed class ArchitectureTests {
    static readonly CheckResult Result = Umpire.Check<SampleDefinition>(typeof(Sample.Note).Assembly);

    [Test]
    public void Binds_types_by_folder() {
        foreach (var type in Result.Architecture.Types) TestContext.Out.WriteLine(type);
        Assert.That(Bound("PayHandler"), Is.EqualTo("Features/{Feature}/Slices/{Slice}"));
        Assert.That(Bound("Note"), Is.EqualTo("Features/{Feature}/Domain"));
        Assert.That(Bound("NotesFeature"), Is.EqualTo("Features/{Feature}"));
    }

    [Test]
    public void Gives_the_expected_findings() {
        foreach (var finding in Result.Findings) TestContext.Out.WriteLine(finding);
        Assert.That(Result.Findings.Select(f => f.ToString()), Is.EquivalentTo(new[] {
            "Features/Notes/Slices/ListNotes/ListNotes.cs: Sample.ListNotesHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
            "Features/Billing/Slices/Pay/PayHandler.cs: Sample.PayHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
            "Features/Billing/Domain/Invoice.cs: Sample.Invoice: Domain must be sealed",
        }));
    }

    [Test]
    public void Rules_are_data() {
        foreach (var rule in new SampleDefinition().RuleList) TestContext.Out.WriteLine(rule.Description);
        var policy = new SampleDefinition().RuleList.OfType<UsePolicy>().Single();
        Assert.That(policy.Rules[1], Is.EqualTo(new UseRule(typeof(Feature), typeof(Domain), new InOther(typeof(Feature)), true)));
    }

    static string Bound(string name) => Result.Architecture.Types.Single(t => t.Type.Name == name).Part.ToString();
}
