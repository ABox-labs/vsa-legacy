namespace Good.Slices.DeleteItem;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class DeleteItemHandler : CommandHandler<DeleteItemCommand, DeleteItemResponse> {
    public override Task<Result<DeleteItemResponse>> HandleAsync(IEnvelope<DeleteItemCommand> envelope) =>
        Task.FromResult<Result<DeleteItemResponse>>(new DeleteItemResponse(envelope.Message.Id));
}
