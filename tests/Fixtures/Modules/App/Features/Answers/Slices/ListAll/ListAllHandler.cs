namespace Answers.Slices.ListAll;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class ListAllHandler : CommandHandler<ListAllCommand, ListAllResponse> {
    public override Task<Result<ListAllResponse>> HandleAsync(IEnvelope<ListAllCommand> envelope) =>
        Task.FromResult<Result<ListAllResponse>>(new ListAllResponse(3));
}
