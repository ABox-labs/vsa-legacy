using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace Umpire.Spike.Workspace;

public static class ProjectCompiler {
    public static IReadOnlyList<Compilation> Compile(IReadOnlyList<string> projects) => CompileAsync(projects).GetAwaiter().GetResult();

    static async Task<IReadOnlyList<Compilation>> CompileAsync(IReadOnlyList<string> projects) {
        using var workspace = MSBuildWorkspace.Create();
        workspace.RegisterWorkspaceFailedHandler(e => Console.Error.WriteLine(e.Diagnostic));
        foreach (var project in projects) await workspace.OpenProjectAsync(project);
        var paths = projects.Select(Path.GetFullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var compilations = new List<Compilation>();
        foreach (var project in workspace.CurrentSolution.Projects.Where(p => paths.Contains(p.FilePath!)))
            compilations.Add((await project.GetCompilationAsync())!);
        return compilations;
    }
}
