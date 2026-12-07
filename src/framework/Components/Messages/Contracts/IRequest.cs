namespace Umpire.Messages.Contracts;

// A message that a host can send: a request has one handler and gives one response.
public interface IRequest<TResponse> : IMessage<TResponse>;
