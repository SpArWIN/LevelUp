using Shared.Database;
using Shared.UnitOfWork;

namespace Shared.Factory;

public sealed class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UnitOfWorkFactory(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public IUnitOfWork Create() =>
        new UnitOfWork.UnitOfWork(_connectionFactory, true);

    public IUnitOfWork CreateNonTransaction() =>
        new UnitOfWork.UnitOfWork(_connectionFactory, false);
}
