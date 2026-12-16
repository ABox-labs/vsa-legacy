using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Loader;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public static class Check {
    public static int Run(string folder, string? architecture) {
        var step = new StepClock();
        var config = UmpireConfig.Find(folder);
        var projects = Projects(config.Root);
        step.Mark("find");

        var inputs = CscArguments.Of(projects);
        step.Mark("build and arguments");

        var type = ArchitectureType(architecture ?? config.Architecture, inputs.Values);
        var definition = ((Architecture)Activator.CreateInstance(type)!).Build();
        step.Mark("load");

        var facts = FactReader.Read([.. projects.Select(project => ProjectCompiler.Compile(project, inputs[project].Arguments))], config.Root);
        step.Mark("facts");
        var bindings = new Bindings(facts);
        var result = new CheckResult(bindings, definition, Checker.Check(definition, bindings));
        step.Mark("check");

        Report.Print(result, Concepts(type));
        return result.Findings.Count == 0 ? 0 : 1;
    }

    static IReadOnlyList<string> Projects(string root) =>
        [.. Directory.EnumerateFiles(root, "*.csproj", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(root, path).Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj" || part.EndsWith('~')))
            .Order()];

    static Type ArchitectureType(string name, IEnumerable<ProjectInputs> inputs) {
        var assemblies = inputs.SelectMany(input => input.References.Append(input.Output)).Distinct()
            .GroupBy(Path.GetFileNameWithoutExtension).ToDictionary(group => group.Key!, group => group.First());
        AssemblyLoadContext.Default.Resolving += (context, assembly) =>
            assemblies.TryGetValue(assembly.Name!, out var path) ? context.LoadFromAssemblyPath(path) : null;
        var assemblyName = name.Split(',')[1].Trim();
        if (!assemblies.ContainsKey(assemblyName)) throw new InvalidOperationException($"No project of the app references or builds {assemblyName}");
        return Type.GetType(name, throwOnError: true)!;
    }

    static IReadOnlyList<Element> Concepts(Type architecture) =>
        [.. architecture.Assembly.GetReferencedAssemblies().Select(AssemblyLoadContext.Default.LoadFromAssemblyName).Append(architecture.Assembly)
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsSubclassOf(typeof(Concept)) && !type.IsAbstract)
            .Select(type => new Element(type))];
}


public sealed record CheckResult(Bindings Bindings, IReadOnlyList<IRule> Rules, IReadOnlyList<Finding> Findings);


public sealed class StepClock {
    readonly Stopwatch clock = Stopwatch.StartNew();

    public void Mark(string step) {
        Console.WriteLine($"  {step,-12} {clock.ElapsedMilliseconds,6} ms");
        clock.Restart();
    }
}
