namespace PackVariant.Features.Inventory.Slices.AddItem;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class AddItemHandler : RequestHandler<AddItemRequest, AddItemResult> {
    public override Task<Result<AddItemResult>> HandleAsync(IEnvelope<AddItemRequest> envelope) =>
        Task.FromResult<Result<AddItemResult>>(new AddItemResult(1));
}
