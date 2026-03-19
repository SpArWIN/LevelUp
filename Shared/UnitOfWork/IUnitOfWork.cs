using System.Data;

namespace Shared.UnitOfWork;

/// <summary>
/// Единица работы.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IDbConnection Connection { get; }

    IDbTransaction? Transaction { get; }

    Task CommitAsync(CancellationToken ct = default);

    Task RollbackAsync(CancellationToken ct = default);
}
