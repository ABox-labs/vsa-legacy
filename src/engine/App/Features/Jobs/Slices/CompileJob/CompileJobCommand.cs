namespace Jobs.Slices.CompileJob;

using Facts.Domain.Shared.Compile;
using Umpire.Messages.Contracts;

public sealed record CompileJobCommand(
    CompileProject Project, CompileStage Stage, CodeFile? File = null, CodeType? Type = null, bool HasErrors = false)
    : ICommand<CompileJobReport> {
    public static string Name => "compile";
}
