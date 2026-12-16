using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.MsbuildArgs;

public sealed class MsbuildArgsFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var arguments = CscArguments.Of(sources.Projects);
        step("arguments");
        var compilations = sources.Projects.Select(project => ProjectCompiler.Compile(project, arguments[Path.GetFullPath(project)])).ToList();
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
