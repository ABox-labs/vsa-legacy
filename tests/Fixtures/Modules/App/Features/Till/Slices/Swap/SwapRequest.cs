namespace Till.Slices.Swap;

using Umpire.Vsa.Requests;
using Till.Domain.Shared;

public sealed record SwapRequest<TFrom, TTo> : IRequest<string>
    where TFrom : struct, IAmount
    where TTo : struct, IAmount;
