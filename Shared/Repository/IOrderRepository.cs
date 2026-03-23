using Shared.Models;

namespace Shared.Repository;

public interface IOrderRepository
{
    Task<IEnumerable<Order?>> GetOrdersAsync(IEnumerable<int> ids);

    Task<IEnumerable<Order?>> GetAllOrdersAsync();

    Task CreateOrderAsync(IEnumerable<Order> orders);

    Task<bool> UpdateOrderAsync(IEnumerable<Order> orders);

    Task<bool> DeleteOrderAsync(IEnumerable<int> ordersIds);

    Task UpdateOrderStatusAsync(IEnumerable<Order> orders);

    Task<IEnumerable<Order?>>GetByUserIdAsync(IEnumerable<int> userIds);
}
