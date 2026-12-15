using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.MsbuildArgs;

public sealed class MsbuildArgsFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var arguments = sources.Projects.AsParallel().AsOrdered().Select(CscArguments.Of).ToList();
        step("arguments");
        var compilations = sources.Projects.Select((project, index) => ProjectCompiler.Compile(project, arguments[index])).ToList();
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
