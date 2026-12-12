namespace Engine.Tests.OperationHooks;

using Microsoft.Extensions.DependencyInjection;
using Operations.Requests;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;
using Umpire.Vsa.Requests;

public sealed record ProbeOperation : JobOperation<int>;

public sealed record FaultOperation : JobOperation<int>;

public sealed record OtherRequest : IRequest<int>;

public sealed class ProbeOperationHandler : RequestHandler<ProbeOperation, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<ProbeOperation> envelope) => Task.FromResult<Result<int>>(7);
}

public sealed class FaultOperationHandler : RequestHandler<FaultOperation, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<FaultOperation> envelope) =>
        throw new InvalidOperationException("The probe fails.");
}

public sealed class OtherRequestHook(HookCalls calls) : AfterHook<OtherRequest, int> {
    public override Task AfterAsync(IEnvelope<OtherRequest> envelope, Result<int> outcome) {
        calls.Lines.Add("other");
        return Task.CompletedTask;
    }
}

public sealed class EachRequestHook(IServiceProvider services) : AfterHook<IRequest> {
    public override Task AfterAsync(IEnvelope<IRequest> envelope, IMessageResult outcome) {
        services.GetService<HookCalls>()?.Lines.Add($"command:{envelope.Message.GetType().Name}");
        return Task.CompletedTask;
    }
}
