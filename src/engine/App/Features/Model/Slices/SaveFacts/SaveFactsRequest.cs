namespace Model.Slices.SaveFacts;

using Facts.Domain.Shared.Compile;
using Operations.Requests;

public sealed record SaveFactsRequest(CompileProject Project, bool HasErrors)
    : JobOperation<SaveFactsResult> {
    public const int Group = 11;
}
