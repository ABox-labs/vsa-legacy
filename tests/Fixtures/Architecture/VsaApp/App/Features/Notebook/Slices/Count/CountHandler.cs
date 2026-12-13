namespace VsaApp.Features.Notebook.Slices.Count;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class CountHandler : CommandHandler<CountCommand, CountResponse> {
    public override Task<Result<CountResponse>> HandleAsync(IEnvelope<CountCommand> envelope) =>
        Task.FromResult<Result<CountResponse>>(new CountResponse(0));
}
