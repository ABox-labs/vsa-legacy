using System;
using System.Linq;

namespace Umpire.Spike.Binding;

public static class TypeKeys {
    public static string Of(Type type) => type.FullName!;

    public static string Short(string key) => key.Split('.', '+').Last().Split('`')[0];
}
