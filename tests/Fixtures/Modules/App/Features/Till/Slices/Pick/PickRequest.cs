namespace Till.Slices.Pick;

using Umpire.Vsa.Requests;

public sealed record PickRequest<T> : IRequest<string> where T : struct;
