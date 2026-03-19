using System.Data;
using Shared.Database;

namespace Shared.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnectionFactory _factory;
    private readonly bool _useTransaction;
    private IDbTransaction? _transaction;
    private bool _disposed;

    public UnitOfWork(IDbConnectionFactory factory, bool useTransactions, bool useTransaction)
    {
        _factory = factory;
        _useTransaction = useTransaction;
    }

    public IDbConnection Connection
    {

        get
        {
            if (field is null)
            {
                field = _factory.CreateConnection();
                field.Open();
                if (_useTransaction)
                {
                    field.BeginTransaction();
                }
            }
            return field;
        }
    }
    public IDbTransaction? Transaction  => _transaction;

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (!_useTransaction || _transaction is null)
        {
            throw new InvalidOperationException("Cannot commit on a transaction that is not in a transaction");
        }
        try
        {
            _transaction.Commit();

        }
        finally
        {
            ClearTransaction();
        }
        await Task.CompletedTask;
    }


    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (!_useTransaction || _transaction is null)
        {
            throw new InvalidOperationException("Cannot rollback on a transaction that is not in a transaction");
        }
        try
        {
            _transaction.Rollback();
        }
        finally
        {
            ClearTransaction();
        }
        await Task.CompletedTask;
    }


    private void ClearTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Dispose()
    {
        if (!_disposed)
        {

        }
    }
}
