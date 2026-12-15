using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.Buildalyzer;

public sealed class BuildalyzerFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var results = sources.Projects.Select(ProjectAnalysis.Analyze).ToList();
        step("analyze");
        var compilations = results.Select(ProjectCompiler.Compile).ToList<Compilation>();
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
