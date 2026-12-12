namespace Composition.Tests;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;
using Umpire.Kernels;

public sealed class OneAssemblyModuleTests {
    [Test]
    public void The_scan_reads_the_handlers_in_the_root_assembly_of_a_module() {
        var types = new AppTypes(new FixedModules(new OneAssemblyModule()));

        var handlers = types.Implementations(typeof(RequestHandler<,>)).Select(found => found.Implementation);

        Assert.That(handlers, Does.Contain(typeof(OneAssemblyHandler)));
    }

    public sealed class OneAssemblyModule : Module;

    public sealed record OneAssemblyRequest : IRequest<int>;

    public sealed class OneAssemblyHandler : RequestHandler<OneAssemblyRequest, int> {
        public override Task<Result<int>> HandleAsync(IEnvelope<OneAssemblyRequest> envelope) => Task.FromResult<Result<int>>(1);
    }
}
