using System;
using System.Linq;

namespace Umpire.Spike.Binding;

public static class TypeKeys {
    public static string Of(Type type) => type.FullName!;

    public static string Short(string key) => key.Split('.', '+').Last().Split('`')[0];

    public static string Namespace(string key) {
        var outer = key.Split('+')[0];
        var dot = outer.LastIndexOf('.');
        return dot < 0 ? "" : outer.Substring(0, dot);
    }
}
