namespace Versions.Slices.CheckVersions;

using Operations.Requests;
using Versions.Domain.Shared;

public sealed record CheckVersionsRequest(string BlockFolder, string Bin)
    : JobOperation<CheckVersionsResult> {
    public const int Group = 4;
}
