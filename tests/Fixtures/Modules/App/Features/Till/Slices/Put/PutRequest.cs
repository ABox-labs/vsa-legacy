namespace Till.Slices.Put;

using Umpire.Vsa.Requests;
using Till.Domain.Shared;

public sealed record PutRequest<T>(int Amount) : IRequest<int> where T : struct, IAmount;
