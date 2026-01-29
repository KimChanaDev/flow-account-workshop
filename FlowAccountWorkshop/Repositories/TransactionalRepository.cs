using FlowAccountWorkshop.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FlowAccountWorkshop.Repositories;

public abstract class TransactionalRepository (MainContext mainContext): ITransactionalRepository, IDisposable
{
    private readonly MainContext _mainContext = mainContext ?? throw new ArgumentException(nameof(mainContext));
    private IDbContextTransaction? _currentTransaction;
    private bool _disposed;

    public void ExecuteInTransaction(Action action)
    {
        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        strategy.Execute(() =>
        {
            bool isNewTransaction = !HasActiveTransaction();

            try
            {
                if (isNewTransaction)
                    BeginTransaction();

                action();

                if (isNewTransaction)
                {
                    SaveChanges();
                    CommitTransaction();
                }
            }
            catch
            {
                if (isNewTransaction)
                    RollbackTransaction();
                throw;
            }
        });
    }

    public T ExecuteInTransaction<T>(Func<T> func)
    {
        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        return strategy.Execute(() =>
        {
            bool isNewTransaction = !HasActiveTransaction();

            try
            {
                if (isNewTransaction)
                    BeginTransaction();

                T result = func();

                if (isNewTransaction)
                {
                    SaveChanges();
                    CommitTransaction();
                }

                return result;
            }
            catch
            {
                if (isNewTransaction)
                    RollbackTransaction();
                throw;
            }
        });
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
    {
        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            bool isNewTransaction = !HasActiveTransaction();

            try
            {
                if (isNewTransaction)
                    await BeginTransactionAsync(cancellationToken);

                await action();

                if (isNewTransaction)
                {
                    await SaveChangesAsync(cancellationToken);
                    await CommitTransactionAsync(cancellationToken);
                }
            }
            catch
            {
                if (isNewTransaction)
                    await RollbackTransactionAsync(cancellationToken);
                throw;
            }
        });
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> func, CancellationToken cancellationToken = default)
    {
        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            bool isNewTransaction = !HasActiveTransaction();

            try
            {
                if (isNewTransaction)
                    await BeginTransactionAsync(cancellationToken);

                T result = await func();

                if (isNewTransaction)
                {
                    await SaveChangesAsync(cancellationToken);
                    await CommitTransactionAsync(cancellationToken);
                }

                return result;
            }
            catch
            {
                if (isNewTransaction)
                    await RollbackTransactionAsync(cancellationToken);
                throw;
            }
        });
    }


    private bool HasActiveTransaction() => _currentTransaction != null;
    private void BeginTransaction()
    {
        if (_currentTransaction != null)
        {
            throw new InvalidOperationException("A transaction is already");
        }

        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        strategy.Execute(() =>
        {
            _currentTransaction = _mainContext.GetMasterContext.Database.BeginTransaction();
        });
    }

    private async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction != null)
        {
            throw new InvalidOperationException("A transaction is already");
        }

        IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            _currentTransaction = await _mainContext.GetMasterContext.Database.BeginTransactionAsync(cancellationToken);
        });
    }

    private void CommitTransaction()
    {
        try
        {
            if (_currentTransaction == null)
            {
                throw new InvalidOperationException("No active transaction to commit");
            }

            IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
            strategy.Execute(() =>
            {
                _currentTransaction.Commit();
            });
        }
        catch
        {
            RollbackTransaction();
            throw;
        }
        finally
        {
            if (_currentTransaction != null)
            {
                _currentTransaction.Dispose();
                _currentTransaction = null;
            }
        }
    }

    private async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_currentTransaction == null)
            {
                throw new InvalidOperationException("No active transaction to commit");
            }

            IExecutionStrategy strategy = _mainContext.GetMasterContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _currentTransaction.CommitAsync(cancellationToken);
            });
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    private void RollbackTransaction()
    {
        try
        {
            if (_currentTransaction != null)
            {
                _currentTransaction.Rollback();
            }
        }
        finally
        {
            if (_currentTransaction != null)
            {
                _currentTransaction.Dispose();
                _currentTransaction = null;
            }
        }
    }

    private async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    private int SaveChanges() => _mainContext.GetMasterContext.SaveChanges();

    private async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
        => await _mainContext.GetMasterContext.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (_disposed) return;
        _currentTransaction?.Dispose();
        _currentTransaction = null;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}