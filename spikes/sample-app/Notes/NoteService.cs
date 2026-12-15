using SampleApp.Storage;

namespace SampleApp.Notes;

public sealed class NoteService(NoteStore store) {
    public Note Add(string text) {
        var note = new Note(text);
        store.Save(note);
        return note;
    }
}
