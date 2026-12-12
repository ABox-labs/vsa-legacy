namespace Model.Slices.ReadSources;

using Umpire.Vsa.Requests;
using Facts.Domain.Shared;

public sealed record ReadSourcesRequest(string Folder) : IRequest<SourceIndex>;
