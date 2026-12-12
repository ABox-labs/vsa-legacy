namespace Rules.Tests.Strike;

using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;
using Umpire.Vsa.Requests;

public sealed record StrikeRequest(int Damage) : IRequest<int>;

public sealed class StrikeModule : Module;

public sealed class StrikeHandler : RequestHandler<StrikeRequest, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<StrikeRequest> envelope) =>
        Task.FromResult<Result<int>>(envelope.Message.Damage);
}

public sealed class ArmorHook : BeforeHook<StrikeRequest> {
    public override Task<StrikeRequest> BeforeAsync(IEnvelope<StrikeRequest> envelope) =>
        Task.FromResult(envelope.Message with { Damage = Math.Max(0, envelope.Message.Damage - 1) });
}

public sealed class StrikeValidator : Validator<StrikeRequest> {
    public override Error? Validate(IEnvelope<StrikeRequest> envelope) =>
        envelope.Message.Damage < 0 ? new Error("strike.negative", "A strike has no negative damage.") : null;
}
