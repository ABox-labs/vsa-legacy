namespace TagTests;

using Umpire.Architecture;

public sealed class TagTypesTests {
    [Test]
    public void The_scan_of_a_clean_assembly_gives_the_names() {
        var assembly = UnityTagTests.Load(UnityTagTests.Tags);

        var scanned = TagTypes.Scan([assembly]);

        Assert.Multiple(() => {
            Assert.That(scanned.Name(scanned.Parse("billing")), Is.EqualTo("billing"));
            Assert.That(scanned.Name(scanned.Parse("gate:open")), Is.EqualTo("gate:open"));
        });
    }

    [Test]
    public void Scan_throws_with_all_problems() {
        var error = Assert.Throws<InvalidOperationException>(() => TagTypes.Scan([typeof(BadTags).Assembly]))!;

        Assert.Multiple(() => {
            Assert.That(error.Message, Does.Contain("is not a Tag record"));
            Assert.That(error.Message, Does.Contain("has no file form"));
        });
    }
}
