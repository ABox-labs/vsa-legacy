namespace Battle.Slices.PlayCard;

using Umpire.Messages.Contracts;

public sealed record PlayCardCommand(int Mana) : ICommand<PlayCardResponse>;
