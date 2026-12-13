namespace Good.Slices.GetItem;

using Umpire.Messages.Contracts;

public sealed record GetItemCommand(Guid Id) : ICommand<GetItemResponse> {
    public static Effect Effect => Effect.Read;
}

public sealed record GetItemResponse(Guid Id) : IResponse;
