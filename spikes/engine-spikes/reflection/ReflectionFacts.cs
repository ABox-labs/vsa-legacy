using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Reflection;

public sealed class ReflectionFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, string root, string output, Action<string> step) {
        var assemblies = projects.Select(project => SourceBuild.Build(project, output)).ToList();
        step("compile");
        var facts = AssemblyReader.Read(assemblies, root);
        step("facts");
        return facts;
    }
}
