using System.IO;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Newtonsoft.Json;
using Sample.Pack;
using SampleApp.Notes;
using SampleApp.Shared.Time;
using SampleApp.Storage;
using Umpire.Spike.Definition;

namespace SampleRules;

public sealed class SampleArchitecture : SamplePack {
    protected override void DefineRules(RuleBook rules) {
        base.DefineRules(rules);
        rules.For<NoteService>().Denies<Note>();
        rules.For<Storage>().Denies<Note>();
        rules.For<NoteStore>().Denies<Notes>();
        rules.For<Storage>().Denies<Services>().And<Note>();
        rules.For(typeof(Notes)).Denies(typeof(NoteStore));
        rules.For<Storage>().Denies<Clock>();
        rules.For<Storage>().Denies<SharedTime>();
        rules.For<Storage>().Denies<SharedFormat>();
        rules.For<Storage>().Denies<SharedTimeNamespace>();
        rules.For<Storage>().Denies(typeof(JsonConvert));
        rules.For<Storage>().Denies<Json>();
        rules.For<Storage>().Denies(typeof(Path));
        rules.For<Storage>().Denies(typeof(File));
        rules.For<Storage>().Denies(typeof(StringBuilder));
        rules.For<Storage>().Denies(typeof(JsonTypeInfo<>));
        rules.For<Services>().Under<Notes>().Denies<Note>();
        rules.For<Services>().Under<Storage>().Denies<Note>();
        rules.For<Storage>().Denies<Note>().Under<Storage>();
        rules.For<NoteStore>().And<NoteJson>().Denies<Note>();
        rules.For<Storage>().OfType<JsonSerializerContext>().Denies<Note>();
        rules.For<Storage>().Denies<Notes>().InOther<Modules>();
        rules.For<Storage>().Denies<Notes>().InSame<Modules>();
    }
}
