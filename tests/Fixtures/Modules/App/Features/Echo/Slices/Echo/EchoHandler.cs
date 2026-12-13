namespace Echo.Slices.Echo;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class EchoHandler : RequestHandler<EchoRequest, string> {
    public override Task<Result<string>> HandleAsync(IEnvelope<EchoRequest> envelope) =>
        Task.FromResult<Result<string>>(envelope.Message.Text);
}
