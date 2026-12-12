namespace Echo.Slices.Echo;

using Umpire.Vsa.Requests;

public sealed record EchoRequest(string Text) : IRequest<string>;
