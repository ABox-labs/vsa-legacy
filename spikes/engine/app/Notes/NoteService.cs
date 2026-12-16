namespace SampleApp.Notes;

public sealed class NoteService {
    public Note Add(string text) => new(text);
}
