namespace Meters.Slices.ChangeMeter;

using Umpire.Vsa.Requests;

public sealed record ChangeMeterRequest<T>(int Delta) : IRequest<string> where T : struct;
