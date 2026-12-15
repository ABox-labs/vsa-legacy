using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Facts;

public sealed record Use(INamedTypeSymbol Target, string Path, int Line);
