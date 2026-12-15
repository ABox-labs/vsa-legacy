using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Reflection;

public sealed class ReflectionFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        var assemblies = SourceBuild.Build(sources, output);
        step("compile");
        var facts = AssemblyReader.Read(assemblies, sources.Root);
        step("facts");
        return facts;
    }
}
