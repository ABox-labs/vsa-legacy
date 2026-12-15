using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Analyzer;

public static class RulesLoader {
    public static IReadOnlyList<IRule> Load(string assemblyName) {
        var architecture = Assembly.Load(assemblyName).GetTypes().Single(t => t.IsSubclassOf(typeof(Architecture)) && !t.IsAbstract);
        return ((Architecture)Activator.CreateInstance(architecture)!).Build();
    }
}
