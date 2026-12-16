using Umpire.Spike.Definition;

namespace SampleRules;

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

public sealed record Modules : Group;
