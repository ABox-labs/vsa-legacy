using SampleApp.Notes;

namespace SampleApp.Storage;

public class NoteStore : IStore<Note> {
    readonly List<Note> notes = [];

    public void Save(Note item) => notes.Add(item);
}
