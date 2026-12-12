namespace Build.Slices.BuildApp;

using Build.Domain.Shared;
using Operations.Requests;
using Operations.Domain.Shared;

public sealed record BuildAppRequest(string Project, string Bin)
    : JobOperation<BuildAppResult> {
    public const int Group = 1;

    public static readonly string Failed = OperationCode.Of(Group, 1);
}
