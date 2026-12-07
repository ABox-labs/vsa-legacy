namespace Umpire.Kernels;

using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public static class RequestCatalogServiceCollectionExtensions {
    public const string NoCatalogCode = "request.no_catalog";

    public static IServiceCollection AddRequestCatalog(this IServiceCollection services, AppTypes types) =>
        services.AddSingleton(RequestCatalog.Of(types));

    // Binds a name and a JSON object to a request of the catalog, and sends the request on the bus of the scope.
    public static async Task<IMessageResult> SendAsync(this IServiceProvider scope, string name,
        JsonObject values, CancellationToken ct = default) {
        if (scope.GetService<RequestCatalog>() is not { } catalog) {
            return (Result<Unit>)new Error(NoCatalogCode,
                $"The app has no request catalog, so '{name}' has no request. Its kernel registers one.");
        }
        var bound = catalog.Bind(name, values);
        if (bound.Error is { } error) {
            return (Result<Unit>)error;
        }
        return await scope.GetRequiredService<Bus>().PublishObject(bound.Value, ct).ConfigureAwait(false);
    }

    public static string? NoCatalogWarning(IServiceProvider services) =>
        services.GetService<RequestCatalog>() is null
            ? "The app has no request catalog, so a host cannot reach its requests. The kernel of the app registers one."
            : null;
}
