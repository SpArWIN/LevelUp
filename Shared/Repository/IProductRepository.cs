using Shared.Models;

namespace Shared.Repository;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetProductsAsync();

    Task<IEnumerable<Product>> GetProductsAsync(IEnumerable<int> productIds);

    Task CreateProductAsync(IEnumerable<Product> products);

    Task<bool> UpdateProductAsync(IEnumerable<Product> products);

    Task<bool> DeleteProductAsync(IEnumerable<int> productIds);
}
