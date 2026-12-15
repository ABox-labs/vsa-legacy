using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.MsbuildArgs;

public sealed class MsbuildArgsFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, string root, string output, Action<string> step) {
        var arguments = projects.Select(CscArguments.Of).ToList();
        step("arguments");
        var compilations = projects.Select((project, index) => ProjectCompiler.Compile(project, arguments[index])).ToList();
        step("compile");
        var facts = FactReader.Read(compilations, root);
        step("facts");
        return facts;
    }
}
