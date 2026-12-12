namespace Umpire.Kernels;

using Microsoft.Extensions.DependencyInjection;

public static class TypeScanServiceCollectionExtensions {
    public static IServiceCollection AddTypeScan(this IServiceCollection services, TypeScope scope) {
        var types = new TypesOf(scope);
        services.AddSingleton(types.Scope);
        services.AddSingleton(types);
        return services;
    }

    public static IServiceCollection AddTypesOf<TBase>(
        this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped) =>
        services.AddTypesOf(typeof(TBase), lifetime);

    public static IServiceCollection AddTypesOf(
        this IServiceCollection services, Type baseType, ServiceLifetime lifetime = ServiceLifetime.Scoped) {
        if (baseType is null) {
            throw new ArgumentNullException(nameof(baseType));
        }
        TypesOf.In(services)?.Registrations.Add(services, baseType, lifetime);
        return services;
    }
}
