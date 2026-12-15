using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract record Concept {
    public virtual string? Folder => OfTypes.Count == 0 && NameStartsWith == "" && NameEndsWith == "" && Assembly == "" ? GetType().Name : null;
    public virtual IReadOnlyList<Type> OfTypes => [];
    public virtual string NameStartsWith => "";
    public virtual string NameEndsWith => "";
    public virtual string Assembly => "";
}
