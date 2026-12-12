namespace Till.Slices.Put;

using Till.Domain.Shared;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

sealed class RangeValidator<T> : Validator<PutRequest<T>> where T : struct, IAmount {
    public override Error? Validate(IEnvelope<PutRequest<T>> envelope) =>
        envelope.Message.Amount < 0 ? TillErrors.Negative : null;
}
