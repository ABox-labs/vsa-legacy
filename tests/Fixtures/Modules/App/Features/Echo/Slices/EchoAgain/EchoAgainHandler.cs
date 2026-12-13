using Echo.Slices.Echo;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

namespace Echo.Slices.EchoAgain;

sealed class EchoAgainHandler : RequestHandler<EchoRequest, string> {
    public override Task<Result<string>> HandleAsync(IEnvelope<EchoRequest> envelope) =>
        Task.FromResult<Result<string>>(envelope.Message.Text + envelope.Message.Text);
}
