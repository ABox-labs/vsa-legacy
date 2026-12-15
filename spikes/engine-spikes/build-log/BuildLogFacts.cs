using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.BuildLog;

public sealed class BuildLogFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, string root, string output, Action<string> step) {
        var compilations = projects.Select(project => ProjectCompiler.Compile(project, output)).ToList();
        step("compile");
        var facts = FactReader.Read(compilations, root);
        step("facts");
        return facts;
    }
}
