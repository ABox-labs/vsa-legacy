using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract record Concept {
    public virtual string? Folder => OfTypes.Count == 0 && NameStartsWith == "" && NameEndsWith == "" && Assembly == "" && Namespace == "" ? GetType().Name : null;
    public virtual IReadOnlyList<Type> OfTypes => [];
    public virtual string NameStartsWith => "";
    public virtual string NameEndsWith => "";
    public virtual string Assembly => "";
    public virtual string Namespace => "";
}

public abstract record Group : Concept {
    public override string? Folder => "";

    public string? InstanceOf(string? path) {
        if (path is null || Folder is not { } folder) return null;
        var rest = folder == "" ? path : path.StartsWith(folder + "/") ? path.Substring(folder.Length + 1) : null;
        var slash = rest?.IndexOf('/') ?? -1;
        return slash < 0 ? null : rest!.Substring(0, slash);
    }
}
