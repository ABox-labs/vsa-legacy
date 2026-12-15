using Umpire.Spike.Definition;

namespace SampleRules;

public sealed record Notes : Concept;

public sealed record Storage : Concept;

public sealed record Services : Concept {
    public override string NameEndsWith => "Service";
}

public sealed record SharedLibrary : Concept {
    public override string? Folder => "Shared";
}

public sealed record Json : Concept {
    public override string Assembly => "Newtonsoft.Json";
}
