namespace Greet.Slices.Greet;

using Umpire.Messages.Contracts;

public sealed record GreetCommand(
    string Name,
    int Code = 0,
    GreetStyle Style = GreetStyle.Plain,
    GreetMarks Marks = GreetMarks.None,
    int ExitCode = 0)
    : ICommand<GreetResponse>;
