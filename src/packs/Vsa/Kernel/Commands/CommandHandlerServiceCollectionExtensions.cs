namespace Umpire.Vsa.Commands;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public static class CommandHandlerServiceCollectionExtensions {
    public static IServiceCollection AddCommandHandlers(this IServiceCollection services) =>
        services.AddTypesOf(typeof(CommandHandler<,>)).AddPipeline(new PipelineBuilder(typeof(ICommand<>)));
}
