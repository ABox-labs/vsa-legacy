using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using SampleApp.Notes;
using SampleApp.Shared.Time;

namespace SampleApp.Storage;

public class NoteStore(Clock clock) {
    readonly List<Note> notes = [];

    public void Save(Note note) => notes.Add(note);

    public string Export() => JsonConvert.SerializeObject(notes) + clock.Now();

    public string Describe() => new Text().Append(notes.Count).ToString();

#if STORAGE_AUDIT
    public string AuditFolder() => Path.GetTempPath();
#endif

#if STORAGE_NEVER
    public bool Exists() => File.Exists("notes.json");
#endif
}
