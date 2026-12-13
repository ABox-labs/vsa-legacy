namespace Resources.Slices.ChangeResource;

using Umpire.Vsa.Requests;
using Resources.Domain.Shared;

public sealed record ChangeResourceRequest(ResourceKey Resource, int Delta) : IRequest<ChangeResourceResult>;
