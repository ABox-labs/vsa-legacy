using System.Diagnostics;
using System.Runtime.CompilerServices;
using Basic.CompilerLog.Util;
using Microsoft.CodeAnalysis;
using NUnit.Framework;
using Rules;

namespace Tests;

public sealed class RulesTests {
    [Test]
    public void Rules_find_the_uses_in_Source() {
        var clock = Stopwatch.StartNew();
        var compilation = Compile(SourceProject());
        TestContext.Out.WriteLine($"compile: {clock.ElapsedMilliseconds} ms");

        clock.Restart();
        var findings = SourceRules.All.SelectMany(rule => rule.Check(compilation)).Distinct().ToList();
        TestContext.Out.WriteLine($"check: {clock.ElapsedMilliseconds} ms");
        foreach (var finding in findings) TestContext.Out.WriteLine(finding);

        Assert.That(findings, Is.EqualTo(new[] {
            "Code.cs(9): PayHandler uses SqlRepository: Handler must not use Repository",
            "Code.cs(10): PayHandler uses SqlRepository: Handler must not use Repository",
        }));
    }

    // The compile of Source: a build with no compile writes the csc arguments to a binlog.
    // The test project references Source, so its DLL and the DLLs of its references exist.
    // Its own obj folder: the compile target is never up to date, so MSBuild always runs it.
    static Compilation Compile(string project) {
        var binlog = Path.Combine(Path.GetTempPath(), $"rules-{Guid.NewGuid():N}.binlog");
        using (var process = Process.Start("dotnet", ["build", project, "-t:Compile", "-p:SkipCompilerExecution=true",
                   "-p:ProvideCommandLineArgs=true", "-p:BuildProjectReferences=false", "-p:IntermediateOutputPath=obj/check/", $"-bl:{binlog}", "-v:q", "-nologo"])) {
            process.WaitForExit();
        }
        using var reader = CompilerCallReaderUtil.Create(binlog, null, null);
        var call = reader.ReadAllCompilerCalls(c => c.IsCSharp).Single();
        return reader.ReadCompilationData(call).Compilation;
    }

    static string SourceProject([CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", "Source", "Source.csproj"));
}
