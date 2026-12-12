namespace Good.Slices.DeleteItem;

using Umpire.Messages.Contracts;

public sealed record DeleteItemCommand(Guid Id) : ICommand<DeleteItemResponse> {
    public static Effect Effect => Effect.Delete;
}

public sealed record DeleteItemResponse(Guid Id) : IResponse;
