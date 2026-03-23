using Shared.Factory;
using Shared.Models;
using Shared.Repository;

namespace Shared.Service;

public sealed class DemoService
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public DemoService(IUnitOfWorkFactory unitOfWorkFactory)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
    }

    public async Task CreateUsersAsync(List<(string name, string email)> usersData)
    {
        using var unitOfWork = _unitOfWorkFactory.Create();

        try
        {
            var usersRepo = new UserRepository(unitOfWork);
            var users = usersData.Select(x => new User()
            {
                Id = Guid.NewGuid().Variant,
                CreatedAt = DateTime.UtcNow,
                Email = x.email,
                Username = x.name,
            });
            await usersRepo.CreateUserAsync(users);
            await unitOfWork.CommitAsync();
        }
        catch (Exception e)
        {
            await unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<User?>> GetUsersAsync(List<int> userIds)
    {
        using var unitOfWork = _unitOfWorkFactory.CreateNonTransaction();
        var userRepository = new UserRepository(unitOfWork);
        return await userRepository.GetUserByIdAsync(userIds);
    }

    public async Task<bool> UpdateUsersAsync(List<(int id, string name, string email)> usersData)
    {
        using var unitOfWork = _unitOfWorkFactory.Create();
        try
        {

            var usersRepo = new UserRepository(unitOfWork);
            var users = usersData.Select(x => new User()
            {
                Id = x.id,
                CreatedAt = DateTime.UtcNow,
                Email = x.email,
                Username = x.name,
            });
            var affected =  await usersRepo.UpdateUserAsync(users);
            await unitOfWork.CommitAsync();
            return affected;
        }
        catch (Exception e)
        {
           await unitOfWork.RollbackAsync();
            throw;
        }

    }

    public async Task CreateProductsAsync(List<Product> productsData)
    {
        using var unitOfWork = _unitOfWorkFactory.Create();
        try
        {
            var  productsRepository = new ProductRepository(unitOfWork);
            await productsRepository.CreateProductAsync(productsData);
            await unitOfWork.CommitAsync();
        }
        catch (Exception)
        {
            await unitOfWork.RollbackAsync();
            throw;
        }

    }

    public async Task<IEnumerable<Product?>> GetAllProductsAsync()
    {
        using var uow =  _unitOfWorkFactory.CreateNonTransaction();
        var productsRepos = new ProductRepository(uow);
        return await productsRepos.GetProductsAsync();
    }

    public async Task CreateProductsAsync(List<(int Stock, decimal price, string ProductName)> productsData)
    {
        using var uow = _unitOfWorkFactory.Create();
        var productsRepos = new ProductRepository(uow);
        var products = productsData.Select(x => new Product()
        {
            Id = Guid.NewGuid().Variant,
            Name = x.ProductName,
            Price = x.price,
            Stock = x.Stock,
        });
        await productsRepos.CreateProductAsync(products);
        await uow.CommitAsync();
    }

    public async Task CreateOrdersAsync(List<(int userId, decimal price, string productName)> ordersData)
    {
        using var uow = _unitOfWorkFactory.Create();
        var orderRepository = new OrderRepository(uow);
        var orders = ordersData.Select(x => new Order()
        {
            Id = Guid.NewGuid().Variant,
            Amount = x.price,
            Status = "pending",
            OrderDate = DateTime.UtcNow,
            UserId = x.userId,
        });
        await orderRepository.CreateOrderAsync(orders);
        await uow.CommitAsync();

    }

    public async Task<IEnumerable<Order?>> GetOrdersAsync(List<int> usersIds)
    {
        using var uow = _unitOfWorkFactory.CreateNonTransaction();
        var productRepository = new OrderRepository(uow);
        return await productRepository.GetOrdersAsync(usersIds);
    }


}
