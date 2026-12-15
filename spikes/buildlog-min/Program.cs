using System.Diagnostics;
using Basic.CompilerLog.Util;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Usage: dotnet run -- <project.csproj>            build with a binlog, read it, check
//        dotnet run -- <project.csproj> --rsp      same, but read the compile from a response file (the Unity input)
//        dotnet run -- <project.csproj> --nogen    the compile before the generators: faster, no generated types
var project = Path.GetFullPath(args[0]);
var root = Path.GetDirectoryName(project)!;
var clock = Stopwatch.StartNew();
void Step(string name) { Console.WriteLine($"{name,-8} {clock.ElapsedMilliseconds,6} ms"); clock.Restart(); }

// 1. The statement: it makes a rule record. The record holds its data and its logic.
var rule = Rule.For<Feature>().Denies<Feature>().InOther<Feature>();

// 2. A build with no compile (as Buildalyzer): MSBuild gives the csc arguments, and csc does not run.
//    The DLLs of the references must exist: build the project one time before.
var binlog = Path.Combine(Path.GetTempPath(), $"check-{Guid.NewGuid():N}.binlog");
Run("dotnet", "build", project, "-p:SkipCompilerExecution=true", "-p:ProvideCommandLineArgs=true",
    "-p:BuildProjectReferences=false", $"-bl:{binlog}", "-v:q", "-nologo");
Step("build");

// 3. The exact compile of the project: from the binlog, or from a response file.
Compilation compilation;
using (var reader = CompilerCallReaderUtil.Create(binlog, null, null)) {
    var call = reader.ReadAllCompilerCalls(c => c.IsCSharp && c.ProjectFilePath == project).First();
    if (args.Contains("--rsp")) {
        var rsp = Path.ChangeExtension(binlog, ".rsp");
        File.WriteAllLines(rsp, reader.ReadArguments(call).Select(a => a.Contains(' ') && !a.Contains('"') ? $"\"{a}\"" : a));
        compilation = Rsp.Read(rsp, root);
    } else {
        var data = reader.ReadCompilationData(call);
        compilation = args.Contains("--nogen") ? data.Compilation : data.GetCompilationAfterGenerators();
    }
}
Step("read");

// 4. The facts: each type with its path and its uses.
var types = Facts.Read(compilation, root);
Step("facts");

// 5. The check.
var findings = rule.Check(types).Distinct().ToList();
Step("check");

Console.WriteLine($"{types.Count} types, {types.Sum(t => t.Uses.Count)} uses, {findings.Count} findings");
foreach (var finding in findings) Console.WriteLine(finding);

static void Run(string file, params string[] arguments) {
    using var process = Process.Start(new ProcessStartInfo(file, arguments) { RedirectStandardOutput = true })!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException(output);
}

// ---- Definition ----------------------------------------------------------------------------------------------

abstract record Concept(string Folder);
sealed record Feature() : Concept("Features");

static class Rule {
    public static From<T> For<T>() where T : Concept, new() => new(new T());
}

sealed record From<T>(Concept Subject) where T : Concept {
    public To Denies<TTarget>() where TTarget : Concept, new() => new(Subject, new TTarget());
}

sealed record To(Concept Subject, Concept Target) {
    public DeniesInOther InOther<TGroup>() where TGroup : Concept, new() => new(Subject, Target, new TGroup());
}

// The rule: a type in one instance of the group must not use a type in another instance.
sealed record DeniesInOther(Concept Subject, Concept Target, Concept Group) {
    public IEnumerable<string> Check(IReadOnlyList<TypeFact> types) {
        var byName = types.ToDictionary(t => t.Name);
        foreach (var from in types.Where(t => InstanceOf(t, Subject) is not null))
        foreach (var use in from.Uses) {
            if (!byName.TryGetValue(use.Target, out var to) || InstanceOf(to, Target) is null) continue;
            var a = InstanceOf(from, Group);
            var b = InstanceOf(to, Group);
            if (a is not null && b is not null && a != b)
                yield return $"{use.Path}({use.Line}): {from.Name} uses {to.Name}: {Subject.Folder} {a} must not use {Target.Folder} {b}";
        }
    }

    // "Features/Notes/Domain/Note.cs" → "Notes" for the concept with the folder "Features".
    static string? InstanceOf(TypeFact type, Concept concept) {
        var folders = type.Path.Split('/');
        var i = Array.IndexOf(folders, concept.Folder);
        return i >= 0 && i + 2 < folders.Length ? folders[i + 1] : null;
    }
}

// ---- Facts ---------------------------------------------------------------------------------------------------

sealed record TypeFact(string Name, string Path, List<Use> Uses);
sealed record Use(string Target, string Path, int Line);

static class Facts {
    public static List<TypeFact> Read(Compilation compilation, string root) {
        var types = new Dictionary<string, TypeFact>();
        foreach (var tree in compilation.SyntaxTrees) {
            var model = compilation.GetSemanticModel(tree);
            var path = Path.GetRelativePath(root, tree.FilePath).Replace('\\', '/');
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()) {
                if (model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol self) continue;
                var name = self.ToDisplayString();
                if (!types.TryGetValue(name, out var type)) types[name] = type = new TypeFact(name, path, []);
                // Each name in the type, except in nested type declarations.
                foreach (var node in declaration.DescendantNodes(n => n == declaration || n is not BaseTypeDeclarationSyntax)) {
                    var symbol = node switch {
                        SimpleNameSyntax simple => model.GetSymbolInfo(simple).Symbol,
                        ImplicitObjectCreationExpressionSyntax creation => model.GetTypeInfo(creation).Type,
                        _ => null,
                    };
                    var used = symbol as INamedTypeSymbol ?? symbol?.ContainingType;
                    if (used is null || SymbolEqualityComparer.Default.Equals(used, self)) continue;
                    type.Uses.Add(new Use(used.OriginalDefinition.ToDisplayString(), path, node.GetLocation().GetLineSpan().StartLinePosition.Line + 1));
                }
            }
        }
        return [.. types.Values];
    }
}

// ---- The Unity input: a compiler response file (.rsp), with no MSBuild and no binlog ------------------------------

static class Rsp {
    public static Compilation Read(string rsp, string root) {
        var args = CSharpCommandLineParser.Default.Parse([$"@{rsp}"], root, sdkDirectory: null);
        var trees = args.SourceFiles.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f.Path), args.ParseOptions, f.Path));
        var references = args.MetadataReferences.Select(r => MetadataReference.CreateFromFile(r.Reference));
        return CSharpCompilation.Create(args.CompilationName, trees, references, args.CompilationOptions);
    }
}
