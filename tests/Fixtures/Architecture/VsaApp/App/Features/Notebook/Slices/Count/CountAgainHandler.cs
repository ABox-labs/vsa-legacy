namespace VsaApp.Features.Notebook.Slices.Count;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class CountAgainHandler : CommandHandler<CountCommand, CountResponse> {
    public override Task<Result<CountResponse>> HandleAsync(IEnvelope<CountCommand> envelope) =>
        Task.FromResult<Result<CountResponse>>(new CountResponse(1));
}
