using System.Collections.Generic;
using SampleApp.Notes;

namespace SampleApp.Storage;

public class NoteStore {
    readonly List<Note> notes = [];

    public void Save(Note note) => notes.Add(note);
}
