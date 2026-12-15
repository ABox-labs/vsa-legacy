using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.BuildLog;

public sealed class BuildLogFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var compilations = ProjectCompiler.Compile(sources, output);
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
