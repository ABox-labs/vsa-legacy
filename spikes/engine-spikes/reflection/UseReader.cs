using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace Umpire.Spike.Reflection;

public static class UseReader {
    public static IEnumerable<string> Read(TypeDefinition type) =>
        WithGenerated(type).SelectMany(Signature).SelectMany(TypeKey.All).Where(key => !key.Contains('<')).Distinct();

    static IEnumerable<TypeDefinition> WithGenerated(TypeDefinition type) =>
        type.NestedTypes.Where(nested => nested.Name.StartsWith('<')).SelectMany(WithGenerated).Prepend(type);

    static IEnumerable<TypeReference?> Signature(TypeDefinition type) => [
        type.BaseType,
        .. type.Interfaces.Select(i => i.InterfaceType),
        .. Attributes(type),
        .. type.Fields.SelectMany(field => Attributes(field).Prepend(field.FieldType)),
        .. type.Properties.SelectMany(property => Attributes(property).Prepend(property.PropertyType)),
        .. type.Events.SelectMany(e => Attributes(e).Prepend(e.EventType)),
        .. type.Methods.SelectMany(Method),
    ];

    static IEnumerable<TypeReference?> Method(MethodDefinition method) => [
        .. Attributes(method),
        .. Members(method),
        .. method.HasBody ? Body(method.Body) : [],
    ];

    static IEnumerable<TypeReference?> Body(MethodBody body) => [
        .. body.Variables.Select(variable => variable.VariableType),
        .. body.ExceptionHandlers.Select(handler => handler.CatchType),
        .. body.Instructions.SelectMany(instruction => Operand(instruction.Operand)),
    ];

    static IEnumerable<TypeReference?> Operand(object operand) => operand switch {
        TypeReference type => [type],
        MethodReference method => Members(method).Prepend(method.DeclaringType),
        FieldReference field => [field.DeclaringType, field.FieldType],
        _ => [],
    };

    static IEnumerable<TypeReference?> Members(MethodReference method) => [
        method.ReturnType,
        .. method.Parameters.Select(parameter => parameter.ParameterType),
        .. method is GenericInstanceMethod generic ? generic.GenericArguments : [],
    ];

    static IEnumerable<TypeReference> Attributes(ICustomAttributeProvider provider) =>
        provider.CustomAttributes.Select(attribute => attribute.AttributeType);
}
