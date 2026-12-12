namespace Meters.Slices.ChangeMeter;

// An open module service that the open validator needs. The bus closes the validator for each message type,
// also for a type with no [AutoClose] marker, so this service must resolve for each type.
sealed class MeterLog<T> where T : struct {
    readonly List<int> deltas = [];

    public IReadOnlyList<int> Deltas => deltas;

    public void Add(int delta) => deltas.Add(delta);
}
