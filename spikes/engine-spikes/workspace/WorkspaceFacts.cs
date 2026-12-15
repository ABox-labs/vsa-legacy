using System;
using System.Collections.Generic;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Workspace;

public sealed class WorkspaceFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, string root, string output, Action<string> step) {
        var compilations = ProjectCompiler.Compile(projects);
        step("compile");
        var facts = FactReader.Read(compilations, root);
        step("facts");
        return facts;
    }
}
