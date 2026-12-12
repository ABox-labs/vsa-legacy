namespace PackVariant.Features.Inventory.Slices.AddItem;

using Umpire.Vsa.Requests;

public sealed record AddItemRequest(string Name) : IRequest<AddItemResult>;
