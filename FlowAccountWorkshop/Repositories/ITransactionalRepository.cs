namespace FlowAccountWorkshop.Repositories;

public interface ITransactionalRepository
{
    void ExecuteInTransaction(Action action);

    T ExecuteInTransaction<T>(Func<T> func);

    Task ExecuteInTransactionAsync(
        Func<Task> action,
        CancellationToken cancellationToken = default
    );

    Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> func,
        CancellationToken cancellationToken = default
    );
}