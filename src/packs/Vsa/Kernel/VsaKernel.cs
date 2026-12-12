namespace Umpire.Vsa;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Vsa.Commands;
using Umpire.Vsa.Events;
using Umpire.Vsa.Infrastructure;
using Umpire.Vsa.Presenters;
using Umpire.Vsa.Requests;

public class VsaKernel : Kernel {
    protected override void Configure(IServiceCollection services, AppTypes types) {
        services.AddCommandHandlers();
        services.AddEventHandlers();
        services.AddRequestHandlers();
        services.AddPresenters(types);
        services.AddSingleton(typeof(InMemoryStore<,>));
        services.AddScoped(typeof(IRepository<,>), typeof(InMemoryRepository<,>));
    }
}
