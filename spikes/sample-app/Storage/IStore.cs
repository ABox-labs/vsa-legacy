namespace SampleApp.Storage;

public interface IStore<T> {
    void Save(T item);
}
