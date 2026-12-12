namespace Umpire.Serialization;

using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

sealed class CommandConverter(HandledMessages handled) : Converter<ICommand> {
    protected override IEnumerable<Type> Candidates(SerializerContext context) =>
        base.Candidates(context).Where(handled.Contains);
}
