namespace Umpire.Kernels;

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

// The JSON rules of the request catalog. A host gives text values as string nodes, so each rule also reads a value from a string.
public static class RequestJson {
    public static JsonSerializerOptions Options { get; } = new() {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = { new NameEnumConverter(), new TextBoolConverter() },
    };

    // System.Text.Json 8 (the netstandard2.0 package) has no RespectRequiredConstructorParameters:
    // a missing constructor value becomes default(T). So the catalog finds the missing value first.
    internal static string? MissingValue(Type request, JsonObject values) {
        var constructors = request.GetConstructors();
        if (constructors.Any(c => c.GetParameters().Length == 0)) {
            return null;
        }
        var constructor = constructors.FirstOrDefault(c => c.IsDefined(typeof(JsonConstructorAttribute), false))
            ?? (constructors.Length == 1 ? constructors[0] : null);
        return constructor?.GetParameters()
            .Where(p => !p.HasDefaultValue)
            .Select(p => p.Name!)
            .FirstOrDefault(name => !values.Any(pair => string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase)));
    }

    // System.Text.Json reads a bool only from a JSON true or false. A console or query value is the text "true".
    sealed class TextBoolConverter : JsonConverter<bool> {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.TokenType switch {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.String when bool.TryParse(reader.GetString(), out var value) => value,
            _ => throw new JsonException("The value must be true or false."),
        };

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) => writer.WriteBooleanValue(value);
    }

    // JsonStringEnumConverter reads names in any case. With allowIntegerValues false it rejects a number.
    // It also reads "A,B" for an enum with no [Flags], so this converter rejects a list there.
    sealed class NameEnumConverter : JsonConverterFactory {
        static readonly JsonStringEnumConverter Names = new(namingPolicy: null, allowIntegerValues: false);

        public override bool CanConvert(Type typeToConvert) => typeToConvert.IsEnum;

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
            (JsonConverter)Activator.CreateInstance(typeof(Single<>).MakeGenericType(typeToConvert), Names.CreateConverter(typeToConvert, options))!;

        sealed class Single<T>(JsonConverter inner) : JsonConverter<T> where T : struct, Enum {
            readonly JsonConverter<T> names = (JsonConverter<T>)inner;
            readonly bool flags = typeof(T).IsDefined(typeof(FlagsAttribute), false);

            public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                !flags && reader.TokenType == JsonTokenType.String && reader.GetString()!.Contains(',')
                    ? throw new JsonException($"{typeof(T).Name} takes one name. The value is a list.")
                    : names.Read(ref reader, typeToConvert, options);

            public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => names.Write(writer, value, options);
        }
    }
}
