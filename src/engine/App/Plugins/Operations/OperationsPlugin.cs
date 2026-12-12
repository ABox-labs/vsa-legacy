namespace Operations;

using Microsoft.Extensions.DependencyInjection;
using Operations.Requests;
using Operations.Infrastructure;
using Umpire.Kernels;
using Umpire.Messages.Handlers;

public sealed class OperationsPlugin : Module {
    protected override void Configure(IServiceCollection services) {
        services.AddScoped<OperationLog>();
        services.AddScoped<RunOptions>();
        services.AddPipeline(new PipelineBuilder(typeof(JobOperation<>))
            .Runner<OperationRunner>()
            .StopOnThrow(ThrowStop.Handler));
    }
}
