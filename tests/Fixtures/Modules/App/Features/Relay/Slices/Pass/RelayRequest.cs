namespace Relay.Slices.Pass;

using Umpire.Vsa.Requests;

public record RelayRequest<T>(T Value) : IRequest<string>;
