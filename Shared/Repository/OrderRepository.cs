using Shared.Database;
using Shared.Models;
using Shared.UnitOfWork;

namespace Shared.Repository;

public sealed class OrderRepository: RepositoryBase, IOrderRepository
{

    public OrderRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<IEnumerable<Order?>> GetOrdersAsync(IEnumerable<int> ids)
    {
        const string sql = "select * from Orders where Id =  ANY(@ids)";
        return await QueryAsync<Order>(sql);
    }

    public async Task<IEnumerable<Order?>> GetAllOrdersAsync()
    {
        const string sql = "select * from Orders";
        return await QueryAsync<Order>(sql);
    }

    public async Task CreateOrderAsync(IEnumerable<Order> orders)
    {
        const string sql ="insert into Orders (user_id, amount, order_date, status) "
                          + "values (@user_id, @amount, @order_date, @status)";
         await ExecuteAsync(sql, orders);
    }

    public async Task<bool> UpdateOrderAsync(IEnumerable<Order> orders)
    {
        const string sql = "update Orders set user_id=@UserId, Amount=@Amount, order_date=@order_date where id = ANY(@ids) ";
        var affected =  await ExecuteAsync(sql, orders);
        return affected > 0;
    }

    public async Task<bool> DeleteOrderAsync(IEnumerable<int> ordersIds)
    {
        if (!ordersIds.Any())
        {
            return false;
        }
        const string sql = "delete from Orders where Id = ANY(@ids)";
        var affected = await ExecuteAsync(sql, ordersIds);
        return affected > 0;
    }

    public Task UpdateOrderStatusAsync(IEnumerable<Order> orders)
    {
        const string sql = "update Orders set status = @status where id = ANY(@ids) ";
        return ExecuteAsync(sql, orders);
    }

    public async Task<IEnumerable<Order?>> GetByUserIdAsync(IEnumerable<int> userIds)
    {
        const string sql = "select * from Orders where user_id = @user_id";
        return await QueryAsync<Order>(sql, userIds);
    }

}
