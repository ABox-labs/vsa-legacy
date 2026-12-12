namespace Umpire.Vsa.Definition;

using Umpire.Architecture;
using Umpire.Architecture.Blocks;
using Umpire.Messages.Handlers;
using KernelParts = Umpire.Kernels.KernelParts;
using MessagesParts = Umpire.Kernels.MessagesParts;

public record Slice : Block {
    public override string Folder => "Slices";

    protected override void Define(Part part) {
        part.Add<Commands.Contracts>().And<Events.Contracts>().And<Requests.Contracts>()
            .And<Commands.Handlers>().And<Events.Handlers>().And<Requests.Handlers>()
            .And<Hooks>()
            .And<Validators>()
            .InParentFolder();
        part.Add<Commands.Handlers>().Takes<Commands.Contracts>().InSame<Slice>();
        part.Add<Requests.Handlers>().Takes<Requests.Contracts>().InSame<Slice>();
    }

    protected override void Rules(RuleBook rules) {
        rules.For<Slice>().Has<Handler>(Depth.Self).AtLeast(1);
        rules.For<Slice>().Has<Handler>(Depth.Self).OfOneKind();
        rules.For<Commands.Contracts>().Has<Commands.Handlers>(Depth.Self).Exactly(1);
        rules.For<Requests.Contracts>().Has<Requests.Handlers>(Depth.Self).Exactly(1);
        rules.For<Validators>().Uses<Handler>().And<Contract>().And<KernelParts.Messages>().And<MessagesParts.Contracts>()
            .And<Shared>()
            .And<Domain>(Access.Internal).And<Domain.Shared>();
        rules.For<Validators>().Uses<Contract>().InSame<Slice>();
        rules.For<Validators>().Uses<Commands>().And<Events>().And<Requests>().Under<Kernel>();
        rules.For<Validators>().Uses<Contract>().And<Handler>().Under<Plugin>();
    }

    public record Shared : Layer {
        public override string Folder => "Slices/Shared";
    }

    public record Validators : Layer {
        public override IReadOnlyList<Type> OfTypes => [typeof(Validator<>)];
    }
}
