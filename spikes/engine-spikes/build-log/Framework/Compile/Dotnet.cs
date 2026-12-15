using System;
using System.Diagnostics;

namespace Umpire.Spike.Compile;

public static class Dotnet {
    public static string Run(params string[] arguments) {
        using var process = Process.Start(new ProcessStartInfo("dotnet", arguments) { RedirectStandardOutput = true })!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"dotnet {string.Join(' ', arguments)}\n{output}");
        return output;
    }
}
