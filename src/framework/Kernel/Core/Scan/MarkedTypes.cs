namespace Umpire.Kernels;

using System.Reflection;
using Umpire.Markers;

public static class MarkedTypes {
    public static readonly string AutoCloseName = typeof(AutoCloseAttribute).FullName!;

    public static bool IsAutoClose(Type type) =>
        !type.ContainsGenericParameters
        && (type.IsValueType || type is { IsClass: true, IsAbstract: false })
        && Marker(type, AutoCloseName) is not null;

    public static IEnumerable<Type> AutoCloseTypesOf(Assembly assembly) =>
        assembly.GetCustomAttributesData()
            .Where(a => a.AttributeType.FullName == AutoCloseName)
            .Select(a => a.ConstructorArguments is { Count: 1 } arguments && arguments[0].Value is Type type
                ? type
                : null)
            .OfType<Type>();

    static CustomAttributeData? Marker(Type type, string name) {
        for (var t = type; t is not null; t = t.BaseType) {
            if (Declared(t, name) is { } marker) {
                return marker;
            }
        }
        return type.GetInterfaces().Select(i => Declared(i, name)).FirstOrDefault(m => m is not null);
    }

    static CustomAttributeData? Declared(Type type, string name) =>
        type.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType.FullName == name);
}
