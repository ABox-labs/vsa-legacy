namespace Operations.Requests;

using Umpire.Vsa.Requests;
using Operations.Domain.Shared;

public abstract record JobOperation<TResult> : IRequest<TResult>, IJobOperation;
