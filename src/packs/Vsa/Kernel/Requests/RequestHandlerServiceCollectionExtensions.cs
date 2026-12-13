namespace Umpire.Vsa.Requests;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Vsa.Requests;
using Umpire.Messages.Handlers;

public static class RequestHandlerServiceCollectionExtensions {
    public static IServiceCollection AddRequestHandlers(this IServiceCollection services) =>
        services.AddTypesOf(typeof(RequestHandler<,>)).AddPipeline(new PipelineBuilder(typeof(IRequest<>)));
}
