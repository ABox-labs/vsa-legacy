using System.Diagnostics;
using System.Runtime.CompilerServices;
using Spike.Arch;

namespace Sample.Tests;

public sealed class ArchitectureTests {
    static readonly string[] ImplicitUsings =
        ["System", "System.Collections.Generic", "System.IO", "System.Linq", "System.Net.Http", "System.Threading", "System.Threading.Tasks"];

    static readonly IFactSource Reflection = new ReflectionFacts(typeof(Sample.Note).Assembly);
    static readonly IFactSource Source = new SourceFacts(AppFolder(), ImplicitUsings);
    static readonly Lazy<IFactSource> BuildLog = new(() => new BuildLogFacts(
        BuildLogFacts.Make(AppProject(), Path.Combine(Path.GetTempPath(), $"spike-{Guid.NewGuid():N}.binlog")), AppFolder()));
    static readonly IFactSource Workspace = new WorkspaceFacts([AppProject()], AppFolder());

    public static IEnumerable<TestCaseData> Sources() {
        yield return new TestCaseData(Reflection).SetArgDisplayNames("reflection");
        yield return new TestCaseData(Source).SetArgDisplayNames("source");
    }

    // The three inputs of a compile: our folder scan, the build log of the real build, the MSBuild workspace.
    public static IEnumerable<TestCaseData> Compiles() {
        yield return new TestCaseData((Func<IFactSource>)(() => Source)).SetArgDisplayNames("folder");
        yield return new TestCaseData((Func<IFactSource>)(() => BuildLog.Value)).SetArgDisplayNames("buildlog");
        yield return new TestCaseData((Func<IFactSource>)(() => Workspace)).SetArgDisplayNames("workspace");
    }

    // The findings that both sources give. The source adds a line to each.
    static readonly string[] Shared = [
        "Features/Notes/Slices/ListNotes/ListNotes.cs: Sample.ListNotesHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
        "Features/Billing/Slices/Pay/PayHandler.cs: Sample.PayHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
        "Features/Billing/Domain/Invoice.cs: Sample.Invoice: Domain must be sealed",
    ];

    const string ConstUse =
        "Features/Billing/Slices/Pay/PayLimits.cs: Sample.PayLimits: uses Sample.AddNoteLimits: Slice must not use Slice in another Slice";

    [TestCaseSource(nameof(Sources))]
    public void Binds_types_by_folder(IFactSource source) {
        var result = Run(source);
        foreach (var type in result.Architecture.Types.OrderBy(t => t.Name)) TestContext.Out.WriteLine(type);
        Assert.That(Bound(result, "Sample.PayHandler"), Is.EqualTo("Features/{Feature}/Slices/{Slice}"));
        Assert.That(Bound(result, "Sample.Note"), Is.EqualTo("Features/{Feature}/Domain"));
        Assert.That(Bound(result, "Sample.NotesFeature"), Is.EqualTo("Features/{Feature}"));
        Assert.That(result.Architecture.Types.Single(t => t.Name == "Sample.PayHandler").Facts.Paths, Has.Count.EqualTo(2));
    }

    [Test]
    public void Reflection_misses_the_const_use() {
        var findings = Run(Reflection).Findings.Select(f => f.ToString());
        Assert.That(findings, Is.EquivalentTo(Shared));
    }

    [TestCaseSource(nameof(Compiles))]
    public void Source_gives_the_const_use_and_the_lines(Func<IFactSource> source) {
        var findings = Run(source()).Findings;
        Assert.That(findings.Select(f => f with { Line = 0 }).Select(f => f.ToString()), Is.EquivalentTo(Shared.Append(ConstUse)));
        Assert.That(findings.Select(f => f.ToString()), Is.SupersetOf(new[] {
            "Features/Notes/Slices/ListNotes/ListNotes.cs(6): Sample.ListNotesHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
            "Features/Billing/Slices/Pay/PayHandler.cs(10): Sample.PayHandler: uses Sample.AddNoteCommand: Slice must not use Slice in another Slice",
            "Features/Billing/Slices/Pay/PayLimits.cs(5): Sample.PayLimits: uses Sample.AddNoteLimits: Slice must not use Slice in another Slice",
            "Features/Billing/Domain/Invoice.cs(4): Sample.Invoice: Domain must be sealed",
        }));
    }

    [Test]
    public void Source_stops_on_a_compile_error() {
        var noUsings = new SourceFacts(AppFolder(), []);
        var error = Assert.Throws<InvalidOperationException>(() => Umpire.Check<SampleDefinition>(noUsings))!;
        TestContext.Out.WriteLine(error.Message);
        Assert.That(error.Message, Does.Contain("CS0246"));
    }

    [Test]
    public void Rules_are_data() {
        foreach (var rule in new SampleDefinition().RuleList) TestContext.Out.WriteLine(rule.Description);
        var policy = new SampleDefinition().RuleList.OfType<UsePolicy>().Single();
        Assert.That(policy.Rules[1], Is.EqualTo(new UseRule(typeof(Feature), typeof(Domain), new InOther(typeof(Feature)), true)));
    }

    static CheckResult Run(IFactSource source) {
        var watch = Stopwatch.StartNew();
        var result = Umpire.Check<SampleDefinition>(source);
        TestContext.Out.WriteLine($"{source.GetType().Name}: {watch.ElapsedMilliseconds} ms");
        foreach (var finding in result.Findings) TestContext.Out.WriteLine(finding);
        return result;
    }

    static string Bound(CheckResult result, string name) =>
        result.Architecture.Find(name)!.Part.ToString();

    static string AppProject() => Path.Combine(AppFolder(), "App.csproj");

    static string AppFolder([CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", "App"));
}
