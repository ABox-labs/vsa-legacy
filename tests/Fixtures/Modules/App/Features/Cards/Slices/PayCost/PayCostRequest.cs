namespace Cards.Slices.PayCost;

using Umpire.Vsa.Requests;
using Cards.Domain.Shared;

public sealed record PayCostRequest(Cost Cost) : IRequest<PayCostResult>;
