using System.IO;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using Newtonsoft.Json;
using SampleApp.Notes;
using SampleApp.Shared;
using SampleApp.Storage;
using Umpire.Spike.Definition;

namespace SampleRules;

public sealed class SampleArchitecture : Architecture {
    protected override void Rules(RuleBook rules) {
        rules.For<NoteService>().Denies<Note>();
        rules.For<Storage>().Denies<Note>();
        rules.For<NoteStore>().Denies<Notes>();
        rules.For<Storage>().Denies<Notes>();
        rules.For<Storage>().Denies<Services>().And<Note>();
        rules.For(typeof(Notes)).Denies(typeof(NoteStore));
        rules.For<Storage>().Denies<Clock>();
        rules.For<Storage>().Denies<SharedLibrary>();
        rules.For<Storage>().Denies(typeof(JsonConvert));
        rules.For<Storage>().Denies<Json>();
        rules.For<Storage>().Denies(typeof(Path));
        rules.For<Storage>().Denies(typeof(File));
        rules.For<Storage>().Denies(typeof(StringBuilder));
        rules.For<Storage>().Denies(typeof(JsonTypeInfo<>));
    }
}
