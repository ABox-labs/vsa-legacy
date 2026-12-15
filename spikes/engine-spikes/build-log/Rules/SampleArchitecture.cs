using SampleApp.Notes;
using SampleApp.Storage;
using Umpire.Spike.Definition;

namespace SampleRules;

public sealed class SampleArchitecture : Architecture {
    protected override void Rules(RuleBook rules) {
        rules.For<NoteService>().Denies<NoteStore>();
        rules.For<Storage>().Denies<Note>();
        rules.For<NoteService>().Denies<Storage>();
        rules.For<Notes>().Denies<Storage>();
        rules.For<Stores>().Denies<Services>().And<Note>();
        rules.For(typeof(Notes)).Denies(typeof(IStore<>));
    }
}
