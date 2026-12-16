using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Umpire.Spike.Facts;
using Umpire.Spike.Roslyn;

namespace Umpire.Spike.MsbuildArgs;

public sealed class MsbuildArgsFacts : IFactSource {
    public static IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, IReadOnlyDictionary<string, ProjectInputs> inputs, string root) =>
        FactReader.Read([.. projects.Select(project => ProjectCompiler.Compile(project, inputs[project].Arguments))], root);

    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var inputs = CscArguments.Of(sources.Projects);
        step("arguments");
        var compilations = sources.Projects.Select(project => ProjectCompiler.Compile(project, inputs[Path.GetFullPath(project)].Arguments)).ToList();
        step("compile");
        var facts = FactReader.Read(compilations, sources.Root);
        step("facts");
        return facts;
    }
}
