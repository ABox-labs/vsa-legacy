namespace Answers.Slices.GetItem;

using Umpire.Messages.Contracts;

public sealed record GetItemCommand(Guid Id, int Count, bool Loud) : ICommand<GetItemResponse> {
    public static Effect Effect => Effect.Read;
}
