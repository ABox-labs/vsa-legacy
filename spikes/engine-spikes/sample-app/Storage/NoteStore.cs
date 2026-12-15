using System.Collections.Generic;
using Newtonsoft.Json;
using SampleApp.Notes;
using SampleApp.Shared;

namespace SampleApp.Storage;

public class NoteStore(Clock clock) {
    readonly List<Note> notes = [];

    public void Save(Note note) => notes.Add(note);

    public string Export() => JsonConvert.SerializeObject(notes) + clock.Now();
}
