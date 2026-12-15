namespace Spike.Arch;

// The facts of one type, the same for each fact source.
// Name: the metadata name, for example "Sample.Outer+Inner`1". Line 0: the source does not know the line.
public sealed record TypeFacts(string Name, IReadOnlyList<string> Paths, int Line, Traits Traits, IReadOnlyList<Use> Uses) {
    public string Path => Paths[0];
}

public sealed record Use(string Target, string Path, int Line);

public sealed record Traits(bool IsSealed, bool IsAbstract, bool IsStatic, bool IsRecord, bool IsInterface, bool IsStruct);

// A fact source gives the types of the app, or the errors that stop the check.
public interface IFactSource {
    FactsResult Read();
}

public sealed record FactsResult(IReadOnlyList<TypeFacts> Types, IReadOnlyList<string> Errors);
