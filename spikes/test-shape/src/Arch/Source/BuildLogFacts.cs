using System.Diagnostics;
using Basic.CompilerLog.Util;

namespace Spike.Arch;

// Input 2, the build log: the exact compiles of the real build, read from an MSBuild binlog (Basic.CompilerLog).
// Each compile has the files, references, options and analyzers of the real csc call. The generators run again here.
// A binlog has a compile only if csc ran: an up-to-date project gives no compile, so Make uses --no-incremental.
public sealed class BuildLogFacts(string binlog, string root, Func<CompilerCall, bool>? filter = null) : IFactSource {
    public FactsResult Read() {
        using var reader = CompilerCallReaderUtil.Create(binlog, null, null);
        var compilations = reader.ReadAllCompilationData(call => call.IsCSharp && (filter?.Invoke(call) ?? true))
            .Select(data => data.GetCompilationAfterGenerators())
            .ToList();
        if (compilations.Count == 0)
            return new FactsResult([], [$"{binlog}: no C# compile. Build with --no-incremental."]);
        return CompilationFacts.Read(compilations, root);
    }

    // Builds the project with a binlog. Returns the path of the binlog.
    public static string Make(string project, string binlog) {
        var start = new ProcessStartInfo("dotnet", ["build", project, "--no-incremental", $"-bl:{binlog}", "-v:q", "-nologo"]) {
            RedirectStandardOutput = true,
        };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"The build failed:\n{output}");
        return binlog;
    }
}
