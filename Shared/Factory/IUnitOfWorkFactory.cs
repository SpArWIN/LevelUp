using Shared.UnitOfWork;

namespace Shared.Factory;

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();

   IUnitOfWork CreateNonTransaction();
}
