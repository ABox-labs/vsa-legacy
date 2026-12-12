namespace VsaApp.Features.Notebook.Slices.Archive;

using Umpire.Vsa.Requests;

public sealed record ArchiveRequest(string Title) : IRequest<ArchiveResult>;
