using SampleApp.Notes;
using SampleApp.Storage;

var service = new NoteService(new NoteStore());
var note = service.Add("hello");
Console.WriteLine(note.Text);
