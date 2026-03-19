using Shared.UnitOfWork;

namespace Shared.Factory;

public interface IUnitOfWorkFactory
{
    Task<IUnitOfWork> CreateAsync();

    Task<IUnitOfWork> CreateNonTransactionAsync();
}
