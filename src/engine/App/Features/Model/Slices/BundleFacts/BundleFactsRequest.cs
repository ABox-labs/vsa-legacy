namespace Model.Slices.BundleFacts;

using Umpire.Vsa.Requests;

public sealed record BundleFactsRequest(string Sources, string Output) : IRequest<BundleFactsResult>;
