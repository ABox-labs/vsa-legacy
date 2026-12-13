namespace Good.Slices.GetItem;

using Good.Domain;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class GetItemHandler : CommandHandler<GetItemCommand, GetItemResponse> {
    public override Task<Result<GetItemResponse>> HandleAsync(IEnvelope<GetItemCommand> envelope) =>
        Task.FromResult<Result<GetItemResponse>>(new GetItemResponse(new Item(envelope.Message.Id).Id));
}
