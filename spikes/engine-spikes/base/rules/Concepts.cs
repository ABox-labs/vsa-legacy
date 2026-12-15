using Umpire.Spike.Definition;

namespace SampleRules;

public sealed record Notes : Concept;

public sealed record Storage : Concept;

public sealed record Services : Concept {
    public override string NameEndsWith => "Service";
}

public sealed record SharedTime : Concept {
    public override string Assembly => "Shared";
    public override string? Folder => "Time";
}

public sealed record SharedFormat : Concept {
    public override string Assembly => "Shared";
    public override string? Folder => "Format";
}

public sealed record SharedTimeNamespace : Concept {
    public override string Namespace => "SampleApp.Shared.Time";
}

public sealed record Json : Concept {
    public override string Assembly => "Newtonsoft.Json";
}
