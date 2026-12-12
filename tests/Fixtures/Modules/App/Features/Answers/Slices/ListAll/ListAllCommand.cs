namespace Answers.Slices.ListAll;

using Umpire.Messages.Contracts;

public sealed record ListAllCommand : ICommand<ListAllResponse> {
    public static Effect Effect => Effect.Read;
}
