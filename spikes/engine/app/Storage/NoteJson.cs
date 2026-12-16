using System.Collections.Generic;
using System.Text.Json.Serialization;
using SampleApp.Notes;

namespace SampleApp.Storage;

[JsonSerializable(typeof(List<Note>))]
public partial class NoteJson : JsonSerializerContext;
