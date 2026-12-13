namespace Umpire.Vsa.Requests;

using Umpire.Messages.Contracts;

public interface IRequest;

public interface IRequest<TResult> : IRequest, IMessage<TResult>;
