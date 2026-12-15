using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Runner;

public static class RulesLoader {
    public static Assembly Load(string path) {
        var resolver = new AssemblyDependencyResolver(path);
        AssemblyLoadContext.Default.Resolving += (context, name) =>
            resolver.ResolveAssemblyToPath(name) is { } file ? context.LoadFromAssemblyPath(file) : null;
        return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
    }

    public static Architecture Architecture(Assembly assembly) =>
        (Architecture)Activator.CreateInstance(assembly.GetTypes().Single(t => t.IsSubclassOf(typeof(Architecture)) && !t.IsAbstract))!;

    public static IReadOnlyList<Element> Concepts(Assembly assembly) =>
        [.. assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Concept)) && !t.IsAbstract).Select(t => new Element(t))];
}
