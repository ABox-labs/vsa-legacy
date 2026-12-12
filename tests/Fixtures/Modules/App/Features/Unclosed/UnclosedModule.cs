namespace Unclosed;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Unclosed.Domain.Shared;

public sealed class UnclosedModule : Module {
    protected override void Configure(IServiceCollection services) => services.AddTypesOf(typeof(IRack<>));
}
