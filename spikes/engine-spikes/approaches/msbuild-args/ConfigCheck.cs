using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;
using Umpire.Spike.Definition;
using Umpire.Spike.Runner;

namespace Umpire.Spike.MsbuildArgs;

public static class ConfigCheck {
    const string Config = ".umpireconfig";

    public static int Run(string start) {
        var step = new StepClock();
        var root = Root(Path.GetFullPath(start));
        var (type, assemblyName) = Architecture(Path.Combine(root, Config));
        var projects = Projects(root);
        step.Mark("find");

        var inputs = CscArguments.Of(projects, build: true);
        step.Mark("build and arguments");

        var pack = Load(Pack(inputs.Values, assemblyName));
        var definition = ((Architecture)Activator.CreateInstance(pack.GetType(type, throwOnError: true)!)!).Build();
        step.Mark("load");

        var facts = MsbuildArgsFacts.Read(projects, inputs, root);
        step.Mark("facts");
        var bindings = new Bindings(facts);
        var result = new CheckResult(bindings, definition, Checker.Check(definition, bindings));
        step.Mark("check");

        Report.Print(result, RulesLoader.Concepts(pack));
        return result.Findings.Count == 0 ? 0 : 1;
    }

    static string Root(string folder) {
        for (var current = folder; current is not null; current = Path.GetDirectoryName(current))
            if (File.Exists(Path.Combine(current, Config))) return current;
        throw new InvalidOperationException($"No {Config} at or above {folder}");
    }

    static (string Type, string Assembly) Architecture(string config) {
        var match = Regex.Match(File.ReadAllText(config), "^umpire\\.architecture\\s*=\\s*\"([^,\"]+),\\s*([^\"]+)\"", RegexOptions.Multiline);
        if (!match.Success) throw new InvalidOperationException($"{config} has no umpire.architecture");
        return (match.Groups[1].Value.Trim(), match.Groups[2].Value.Trim());
    }

    static IReadOnlyList<string> Projects(string root) =>
        [.. Directory.EnumerateFiles(root, "*.csproj", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(root, path).Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj" || part.EndsWith('~')))
            .Order()];

    static string Pack(IEnumerable<ProjectInputs> inputs, string assemblyName) =>
        inputs.SelectMany(input => input.References).Distinct()
            .FirstOrDefault(path => Path.GetFileNameWithoutExtension(path) == assemblyName)
        ?? throw new InvalidOperationException($"No project of the app references {assemblyName}");

    static Assembly Load(string path) {
        var folder = Path.GetDirectoryName(path)!;
        AssemblyLoadContext.Default.Resolving += (context, name) =>
            File.Exists(Path.Combine(folder, name.Name + ".dll")) ? context.LoadFromAssemblyPath(Path.Combine(folder, name.Name + ".dll")) : null;
        return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
    }
}
