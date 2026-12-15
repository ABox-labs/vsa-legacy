using Basic.CompilerLog.Util;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Compile;

public static class ProjectCompiler {
    public static Compilation Compile(string project) {
        var binlog = Path.Combine(Path.GetTempPath(), $"umpire-{Guid.NewGuid():N}.binlog");
        Dotnet.Run("build", project, "-t:Compile", "-p:SkipCompilerExecution=true", "-p:ProvideCommandLineArgs=true",
            "-p:BuildProjectReferences=false", "-p:BuildingInsideVisualStudio=true", "-p:BuildingProject=false", $"-bl:{binlog}", "-v:q", "-nologo");
        using var reader = CompilerCallReaderUtil.Create(binlog, null, null);
        var call = reader.ReadAllCompilerCalls(c => c.IsCSharp).First();
        return reader.ReadCompilationData(call).Compilation;
    }
}
