namespace Umpire.Vsa.Presenters;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;
using Umpire.Vsa.Events;

public static class PresenterServiceCollectionExtensions {
    public static IServiceCollection AddPresenters(this IServiceCollection services) =>
        services
            .AddTypesOf<Presenter>()
            .AddPipeline(new PipelineBuilder<IntegrationEvent>().Where<IBehaviour, Presenter>().AcrossScopes());
}
