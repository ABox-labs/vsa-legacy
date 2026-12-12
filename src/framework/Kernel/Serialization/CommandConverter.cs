namespace Umpire.Serialization;

using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

sealed class CommandConverter(Pipelines pipelines) : Converter<ICommand> {
    protected override IEnumerable<Type> Candidates(SerializerContext context) =>
        base.Candidates(context).Where(pipelines.Handles);
}
