namespace Meters;

using Meters.Slices.ChangeMeter;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;

public sealed class MetersModule : Module {
    protected override void Configure(IServiceCollection services) {
        services.AddTypesOf<IMeterRule>();
        services.AddSingleton(typeof(MeterCache<>));
        services.AddScoped(typeof(MeterLog<>));
    }
}
