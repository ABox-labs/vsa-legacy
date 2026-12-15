using System;
using System.Collections.Generic;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Workspace;

public sealed class WorkspaceFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var compilations = ProjectCompiler.Compile(sources.Projects);
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
