namespace Umpire.Kernels;

using System.Text.Json;
using System.Text.Json.Nodes;
using Umpire.Messages.Contracts;

// The requests that a host exposes: each type that implements IRequest<TResponse> and has a handler in the app.
// A host gives a name and a JSON object. The catalog finds the type and deserializes the object to the request.
public sealed class RequestCatalog {
    public const string NotFoundCode = "request.not_found";
    public const string AmbiguousCode = "request.ambiguous";
    public const string NotValidCode = "request.not_valid";

    readonly Dictionary<string, Type?> byName = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, Type?> byShortName = new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<Type> requests = [];
    readonly JsonSerializerOptions options;

    RequestCatalog(IEnumerable<Type> requests, AppTypes types, JsonSerializerOptions options) {
        this.options = options;
        foreach (var request in requests) {
            this.requests.Add(request);
            if (request.IsAbstract || request.ContainsGenericParameters) {
                continue;
            }
            var name = RequestNames.Of(request, types);
            byName[name] = byName.ContainsKey(name) ? null : request;
            var shortName = RequestNames.NameOf(request);
            byShortName[shortName] = byShortName.ContainsKey(shortName) ? null : request;
        }
    }

    public IReadOnlyCollection<string> Names => byName.Keys;

    // An app can give its own options. The default is RequestJson.Options.
    public static RequestCatalog Of(AppTypes types, Func<Type, bool>? exposes = null, JsonSerializerOptions? options = null) => new(
        types.Implementations(typeof(IHandler<>))
            .Select(handler => handler.Service.GetGenericArguments()[0])
            .Where(IsRequest)
            .Where(request => exposes is null || exposes(request))
            .Distinct(),
        types,
        options ?? RequestJson.Options);

    public static bool IsRequest(Type message) =>
        message.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>));

    public bool Has(Type message) {
        for (var type = message; type is not null; type = type.BaseType) {
            if (requests.Contains(type)) {
                return true;
            }
        }
        return false;
    }

    public Result<object> Bind(string name, JsonObject values) {
        if (!byName.TryGetValue(name, out var request) && !byShortName.TryGetValue(name, out request)) {
            return new Error(NotFoundCode,
                $"The app has no request with the name '{name}'. The names are: {string.Join(", ", Names.OrderBy(n => n, StringComparer.Ordinal))}.");
        }
        if (request is null) {
            return new Error(AmbiguousCode,
                $"More than one request has the name '{name}'. Give each one its own static Name or Group, or use the full name.");
        }
        if (RequestJson.MissingValue(request, values) is { } missing) {
            return new Error(NotValidCode, $"{request.Name} needs the value '{missing}'.");
        }
        try {
            return values.Deserialize(request, options)
                ?? (Result<object>)new Error(NotValidCode, $"The values of {request.Name} give no request.");
        } catch (Exception e) when (e is JsonException or NotSupportedException or FormatException or ArgumentException) {
            return new Error(NotValidCode, $"The values of {request.Name} are not valid: {e.Message}");
        }
    }
}
