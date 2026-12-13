namespace Rules.Tests.Pay;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;
using Umpire.Vsa.Requests;

public sealed record PayRequest(int Gold) : IRequest<int>;

public sealed class PayLog {
    public List<string> Lines { get; } = [];
}

public sealed class PayModule : Module {
    protected override void Configure(IServiceCollection services) => services.AddSingleton<PayLog>();
}

public sealed class PayAfter(PayLog log) : AfterHook<PayRequest> {
    public override Task AfterAsync(IEnvelope<PayRequest> envelope, IMessageResult outcome) {
        log.Lines.Add("after");
        return Task.CompletedTask;
    }
}

public sealed class PayBefore(PayLog log) : BeforeHook<PayRequest> {
    public override Task<PayRequest> BeforeAsync(IEnvelope<PayRequest> envelope) {
        log.Lines.Add("before");
        return Task.FromResult(envelope.Message);
    }
}

public sealed class PayHandler(PayLog log) : RequestHandler<PayRequest, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<PayRequest> envelope) {
        log.Lines.Add("pay:respond");
        return Task.FromResult<Result<int>>(envelope.Message.Gold * 2);
    }
}

public sealed class PayCheck(PayLog log) : Validator<PayRequest> {
    public override Error? Validate(IEnvelope<PayRequest> envelope) {
        log.Lines.Add("validate");
        return envelope.Message.Gold > 0 ? null : new Error("pay.gold", "Pay one gold or more.");
    }
}
