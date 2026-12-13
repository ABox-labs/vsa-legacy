namespace Umpire.Messages.Handlers;

using Umpire.Config;

public sealed record MessageChecks : IUmpireOptions {
    public MessageCheckLevel NoHandler { get; init; } = MessageCheckLevel.Warning;
    public MessageCheckLevel OnlyDefault { get; init; } = MessageCheckLevel.Info;

    public ConfigKey Key => ConfigKeys.Messages;
}
