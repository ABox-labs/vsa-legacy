namespace Notes.Features.Ping.Slices.Ping;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class PingHandler : CommandHandler<PingCommand, PingResponse> {
    public override Task<Result<PingResponse>> HandleAsync(IEnvelope<PingCommand> envelope) =>
        Task.FromResult<Result<PingResponse>>(new PingResponse("pong"));
}
