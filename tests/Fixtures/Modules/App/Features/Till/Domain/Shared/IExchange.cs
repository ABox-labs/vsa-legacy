namespace Till.Domain.Shared;

public interface IExchange<TFrom, TTo> {
    string Rate { get; }
}
