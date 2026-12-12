namespace Umpire.Kernels;

using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

public sealed class AppTypes {
    readonly AppAssemblies scan = new();
    readonly ConcurrentDictionary<Type, IReadOnlyList<Type>> concreteTypes = new();
    readonly Assembly? appAssembly;
    readonly IModuleProvider provider;
    readonly ModuleScan moduleScan;
    IReadOnlyList<Module>? modules;
    Assembly[]? assemblies;
    Assembly[]? scanned;
    Type[]? loaded;
    Type[]? autoCloseTypes;
    Type[]? declared;
    TypeScope? scope;

    public AppTypes(IModuleProvider? provider = null, Assembly? appAssembly = null) {
        this.provider = provider ?? new ScannedModules();
        moduleScan = new ModuleScan(scan);
        this.appAssembly = appAssembly;
    }

    public IReadOnlyList<Module> Modules => modules ??= InOrder(provider.Modules(moduleScan));

    internal IReadOnlyList<ModuleRoot> Roots => moduleScan.Roots;

    internal static IReadOnlyList<Module> InOrder(IEnumerable<Module> modules) => [.. modules
        .OrderBy(module => module.Name, StringComparer.Ordinal)];

    public static string NameOf(Type rootClass) =>
        rootClass.Namespace is { } name ? name.Substring(name.LastIndexOf('.') + 1) : rootClass.Name;

    public IReadOnlyList<Type> ConcreteTypesOf(Type baseType) =>
        concreteTypes.GetOrAdd(baseType, FindConcreteTypes);

    public TypeScope Scope => scope ??= new TypeScope(
        Scanned(), Modules.Select(module => module.GetType().Namespace).OfType<string>(), AutoCloseTypes());

    public IReadOnlyList<Type> Declared() => declared ??= [.. Loaded()
        .Where(t => !t.ContainsGenericParameters && !t.IsAbstract && (t.IsClass || t.IsValueType))];

    public IReadOnlyList<Type> AutoCloseTypes() => autoCloseTypes ??= [.. Loaded()
        .Where(MarkedTypes.IsAutoClose)
        .Concat(Scanned().SelectMany(MarkedTypes.AutoCloseTypesOf))
        .Distinct()];

    IReadOnlyList<Type> FindConcreteTypes(Type baseType) => [.. Scanned()
        .SelectMany(scan.TypesOf)
        .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
        .Where(t => t.IsSubclassOf(baseType))];

    Type[] Loaded() => loaded ??= [.. Scanned()
        .SelectMany(scan.TypesOf)
        .Where(t => !t.IsDefined(typeof(CompilerGeneratedAttribute)))];

    Assembly[] Assemblies() => assemblies ??= [.. Modules.Select(module => module.GetType().Assembly).Distinct()];

    Assembly[] Scanned() => scanned ??= [.. Assemblies().Append(appAssembly).OfType<Assembly>().Distinct()];
}
