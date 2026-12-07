namespace Umpire.Vsa.Handlers.Requests;

using Umpire.Messages.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Vsa.Contracts.Requests;
using Umpire.Messages.Handlers;

public static class RequestHandlerServiceCollectionExtensions {
    public static IServiceCollection AddRequestHandlers(this IServiceCollection services) =>
        services.AddPipeline(new PipelineBuilder(typeof(IRequest<>))
            .HandlersOf(typeof(RequestHandler<,>))
            .SingleHandler()
            .EndsRun()
            .CallsRequestHandlers());
}
