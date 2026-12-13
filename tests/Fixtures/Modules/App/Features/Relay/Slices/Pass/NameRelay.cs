namespace Relay.Slices.Pass;

public sealed record NameRelay(string Name) : RelayRequest<string>(Name);
