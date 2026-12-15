using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace Spike.Arch;

// The types that one type uses: signatures, attributes and method bodies (IL).
// The uses of generated nested types (lambdas, async, iterators) go to their owner.
public static class TypeReader {
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static IReadOnlySet<Type> Uses(Type type) {
        var raw = new HashSet<Type>();
        foreach (var t in WithGenerated(type)) Read(t, raw);
        var uses = new HashSet<Type>();
        foreach (var t in raw) Normalize(t, uses);
        uses.Remove(type);
        return uses;
    }

    static IEnumerable<Type> WithGenerated(Type type) {
        yield return type;
        foreach (var nested in type.GetNestedTypes(All).Where(IsGenerated))
        foreach (var t in WithGenerated(nested))
            yield return t;
    }

    static bool IsGenerated(Type type) => type.Name.StartsWith('<') || type.IsDefined(typeof(CompilerGeneratedAttribute), false);

    static void Read(Type type, HashSet<Type> uses) {
        if (type.BaseType is { } baseType) uses.Add(baseType);
        uses.UnionWith(type.GetInterfaces());
        Attributes(type.CustomAttributes, uses);
        foreach (var field in type.GetFields(All)) { uses.Add(field.FieldType); Attributes(field.CustomAttributes, uses); }
        foreach (var property in type.GetProperties(All)) { uses.Add(property.PropertyType); Attributes(property.CustomAttributes, uses); }
        foreach (var method in type.GetMethods(All).Cast<MethodBase>().Concat(type.GetConstructors(All))) {
            if (method is MethodInfo info) uses.Add(info.ReturnType);
            uses.UnionWith(method.GetParameters().Select(p => p.ParameterType));
            Attributes(method.CustomAttributes, uses);
            Body(method, uses);
        }
    }

    static void Attributes(IEnumerable<CustomAttributeData> attributes, HashSet<Type> uses) =>
        uses.UnionWith(attributes.Select(a => a.AttributeType));

    // Map a used type to the types that a rule can bind: no arrays, no closed generics, no generated types.
    static void Normalize(Type type, HashSet<Type> uses) {
        if (type.HasElementType) { Normalize(type.GetElementType()!, uses); return; }
        if (type.IsGenericParameter) return;
        if (type.IsGenericType && !type.IsGenericTypeDefinition) {
            foreach (var argument in type.GetGenericArguments()) Normalize(argument, uses);
            type = type.GetGenericTypeDefinition();
        }
        while (type.IsNested && IsGenerated(type)) type = type.DeclaringType!;
        uses.Add(type);
    }

    // ---- IL ----------------------------------------------------------------

    static readonly OpCode[] One = new OpCode[0x100];
    static readonly OpCode[] Two = new OpCode[0x100];

    static TypeReader() {
        foreach (var field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)) {
            var code = (OpCode)field.GetValue(null)!;
            var value = (ushort)code.Value;
            if (value < 0x100) One[value] = code;
            else if ((value & 0xff00) == 0xfe00) Two[value & 0xff] = code;
        }
    }

    static void Body(MethodBase method, HashSet<Type> uses) {
        var body = method.GetMethodBody();
        if (body is null) return;
        uses.UnionWith(body.LocalVariables.Select(l => l.LocalType));
        var il = body.GetILAsByteArray() ?? [];
        var typeArgs = method.DeclaringType is { IsGenericType: true } d ? d.GetGenericArguments() : null;
        var methodArgs = method.IsGenericMethod ? method.GetGenericArguments() : null;

        var i = 0;
        while (i < il.Length) {
            var code = il[i] == 0xfe ? Two[il[++i]] : One[il[i]];
            i++;
            switch (code.OperandType) {
                case OperandType.InlineNone: break;
                case OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar: i += 1; break;
                case OperandType.InlineVar: i += 2; break;
                case OperandType.InlineI8 or OperandType.InlineR: i += 8; break;
                case OperandType.InlineSwitch: i += 4 + 4 * BitConverter.ToInt32(il, i); break;
                case OperandType.InlineType or OperandType.InlineTok or OperandType.InlineMethod or OperandType.InlineField:
                    Token(method.Module, BitConverter.ToInt32(il, i), typeArgs, methodArgs, uses);
                    i += 4;
                    break;
                default: i += 4; break;
            }
        }
    }

    static void Token(Module module, int token, Type[]? typeArgs, Type[]? methodArgs, HashSet<Type> uses) {
        MemberInfo? member;
        try { member = module.ResolveMember(token, typeArgs, methodArgs); }
        catch (ArgumentException) { return; }
        switch (member) {
            case Type type: uses.Add(type); break;
            case FieldInfo field: uses.Add(field.DeclaringType!); uses.Add(field.FieldType); break;
            case MethodBase called:
                uses.Add(called.DeclaringType!);
                if (called.IsGenericMethod) uses.UnionWith(called.GetGenericArguments());
                break;
        }
    }
}
