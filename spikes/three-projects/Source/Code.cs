namespace Source;

// X and its children
public abstract class Handler;

// Finding: a child of X uses a child of Y, through var and a method call. The word "SqlRepository" is not here.
public sealed class PayHandler(Factory factory) : Handler {
    public int Run() {
        var repository = factory.Make();
        return repository.Count();
    }
}

public sealed class CleanHandler : Handler;

// Y and its children
public class Repository {
    public virtual int Count() => 0;
}

public sealed class SqlRepository : Repository;

// Not X: no finding
public sealed class Factory {
    public SqlRepository Make() => new();
}
