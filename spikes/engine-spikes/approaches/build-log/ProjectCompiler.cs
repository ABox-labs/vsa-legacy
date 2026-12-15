using System.Collections.Generic;
using System.IO;
using System.Linq;
using Basic.CompilerLog.Util;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Facts;
using Umpire.Spike.Runner;

namespace Umpire.Spike.BuildLog;

public static class ProjectCompiler {
    public static IReadOnlyList<Compilation> Compile(Sources sources, string output) {
        var binlog = Path.Combine(output, "check.binlog");
        Dotnet.Run("build", sources.Entry, "-t:Compile", "-p:SkipCompilerExecution=true", "-p:ProvideCommandLineArgs=true",
            "-p:NonExistentFile=__umpire__/__always__", $"-bl:{binlog}", "-v:q", "-nologo");
        var projects = sources.Projects.ToHashSet();
        using var reader = CompilerCallReaderUtil.Create(binlog, null, null);
        return [.. reader.ReadAllCompilerCalls(call => call.IsCSharp && projects.Contains(call.ProjectFilePath))
            .DistinctBy(call => call.ProjectFilePath)
            .Select(call => reader.ReadCompilationData(call).Compilation)];
    }
}
