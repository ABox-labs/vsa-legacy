using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace Spike.Arch;

// Input 3, the MSBuild workspace (as dotnet format and Roslynator): MSBuild evaluates the projects and gives
// the files, references and options. The compile of each project includes the output of its generators.
public sealed class WorkspaceFacts(IReadOnlyList<string> projects, string root) : IFactSource {
    public FactsResult Read() {
        using var workspace = MSBuildWorkspace.Create();
        var loadErrors = new List<string>();
        workspace.RegisterWorkspaceFailedHandler(e => {
            if (e.Diagnostic.Kind == WorkspaceDiagnosticKind.Failure) loadErrors.Add("workspace: " + e.Diagnostic.Message);
        });
        foreach (var project in projects) workspace.OpenProjectAsync(project).GetAwaiter().GetResult();

        var compilations = workspace.CurrentSolution.Projects
            .Where(p => p.Language == LanguageNames.CSharp)
            .Select(p => p.GetCompilationAsync().GetAwaiter().GetResult()!)
            .ToList();
        var facts = CompilationFacts.Read(compilations, root);
        return facts with { Errors = [.. loadErrors, .. facts.Errors] };
    }
}
