namespace Meters.Slices.ChangeMeter;

using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

sealed class ChangeMeterValidator<T>(MeterLog<T> log) : Validator<ChangeMeterRequest<T>> where T : struct {
    public override Error? Validate(IEnvelope<ChangeMeterRequest<T>> envelope) {
        log.Add(envelope.Message.Delta);
        return envelope.Message.Delta == 0 ? MeterErrors.NoChange : null;
    }
}
