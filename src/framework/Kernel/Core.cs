namespace Umpire.Kernels;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Umpire.Config;
using Umpire.Messages.Handlers;
using Umpire.Serialization;

sealed class Core(HostArguments arguments) : Kernel {
    protected override void Configure(IServiceCollection services, AppTypes types) {
        services.TryAddSingleton(arguments);
        services.AddSingleton(types);
        services.AddTypeScan(types.Scope);
        services.TryAddSingleton<AppStop>();
        services.TryAddSingleton(_ => UmpireConfig.In(AppContext.BaseDirectory).Get<MessageChecks>());
        services.AddBus();
        services.AddSerializer(types);
    }
}
