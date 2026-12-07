namespace Umpire.Kernels;

using Umpire.Messages.Contracts;

// The requests that a host exposes: each type that implements IRequest<TResponse> and has a handler in the app.
// A text host binds a name and text values to a request here, and sends the request as it is.
public sealed class RequestCatalog {
    public const string NotFoundCode = "request.not_found";
    public const string AmbiguousCode = "request.ambiguous";

    readonly Dictionary<string, RequestBinder?> byName = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, RequestBinder?> byShortName = new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<Type> requests = [];

    RequestCatalog(IEnumerable<Type> requests, AppTypes types) {
        foreach (var request in requests) {
            this.requests.Add(request);
            if (request.IsAbstract || request.ContainsGenericParameters) {
                continue;
            }
            var binder = new RequestBinder(request);
            var name = RequestNames.Of(request, types);
            byName[name] = byName.ContainsKey(name) ? null : binder;
            var shortName = RequestNames.NameOf(request);
            byShortName[shortName] = byShortName.ContainsKey(shortName) ? null : binder;
        }
    }

    public IReadOnlyCollection<string> Names => byName.Keys;

    public static RequestCatalog Of(AppTypes types, Func<Type, bool>? exposes = null) => new(
        types.Implementations(typeof(IHandler<>))
            .Select(handler => handler.Service.GetGenericArguments()[0])
            .Where(IsRequest)
            .Where(request => exposes is null || exposes(request))
            .Distinct(),
        types);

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

    public Result<object> Bind(string name, IReadOnlyDictionary<string, string?> values) {
        if (byName.TryGetValue(name, out var binder) || byShortName.TryGetValue(name, out binder)) {
            return binder is null
                ? new Error(AmbiguousCode,
                    $"More than one request has the name '{name}'. Give each one its own static Name or Group, or use the full name.")
                : binder.Bind(values);
        }
        return new Error(NotFoundCode,
            $"The app has no request with the name '{name}'. The names are: {string.Join(", ", Names.OrderBy(n => n, StringComparer.Ordinal))}.");
    }
}
