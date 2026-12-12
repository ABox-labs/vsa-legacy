namespace Model.Slices.CheckCompilation;

using Facts.Domain.Shared.Compile;
using Operations.Requests;

public sealed record CheckCompilationRequest(CompileProject Project, CompileStage Stage, CodeType? Type = null)
    : JobOperation<CheckCompilationResult> {
    public const int Group = 10;
}
