using System;
using System.IO;
using System.Linq;
using Basic.CompilerLog.Util;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Runner;

namespace Umpire.Spike.BuildLog;

public static class ProjectCompiler {
    public static Compilation Compile(string project, string output) {
        var binlog = Path.Combine(output, $"{Path.GetFileNameWithoutExtension(project)}.binlog");
        Dotnet.Run("build", project, "-t:Compile", "-p:SkipCompilerExecution=true", "-p:ProvideCommandLineArgs=true",
            "-p:BuildProjectReferences=false", "-p:NonExistentFile=__umpire__/__always__", $"-bl:{binlog}", "-v:q", "-nologo");
        using var reader = CompilerCallReaderUtil.Create(binlog, null, null);
        var call = reader.ReadAllCompilerCalls(c => c.IsCSharp).First();
        return reader.ReadCompilationData(call).Compilation;
    }
}
