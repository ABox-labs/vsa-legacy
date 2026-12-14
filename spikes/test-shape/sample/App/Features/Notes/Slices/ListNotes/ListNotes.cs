namespace Sample;

public sealed class ListNotesHandler {
    // Violation: a slice uses another slice, in a method body only.
    public int Count() {
        var probe = new AddNoteCommand("x");
        return probe.Text.Length;
    }
}
