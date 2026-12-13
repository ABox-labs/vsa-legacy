namespace VsaApp.Features.Notebook.Slices.Peek;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class PeekHandler : CommandHandler<PeekCommand, PeekResponse> {
    public override Task<Result<PeekResponse>> HandleAsync(IEnvelope<PeekCommand> envelope) =>
        Task.FromResult<Result<PeekResponse>>(new PeekResponse());
}
