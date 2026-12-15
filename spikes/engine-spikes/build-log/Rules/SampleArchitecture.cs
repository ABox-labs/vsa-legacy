using SampleApp.Notes;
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
    }
}
