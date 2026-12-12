namespace Answers.Slices.GetItem;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class GetItemHandler : CommandHandler<GetItemCommand, GetItemResponse> {
    public override Task<Result<GetItemResponse>> HandleAsync(IEnvelope<GetItemCommand> envelope) =>
        Task.FromResult<Result<GetItemResponse>>(new GetItemResponse(envelope.Message.Id, envelope.Message.Count, envelope.Message.Loud));
}
