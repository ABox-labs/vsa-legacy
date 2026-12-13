namespace Till.Domain;

using Till.Domain.Shared;
using Till.Slices.Put;

public sealed class Entry<T> : IEntry<PutRequest<T>> where T : struct, IAmount {
    Type IEntry<PutRequest<T>>.Entry => GetType();
}
