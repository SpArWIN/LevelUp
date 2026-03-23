using Shared.Database;
using Shared.Models;
using Shared.UnitOfWork;

namespace Shared.Repository;

public sealed class ProductRepository: RepositoryBase, IProductRepository
{

    public ProductRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        const string sql = "select * from products";
        return await QueryAsync<Product>(sql);
    }

    public async Task<IEnumerable<Product>> GetProductsAsync(IEnumerable<int> productIds)
    {
        const string sql = "select * from products where id = ANY(@ids)";
        return await QueryAsync<Product>(sql, productIds);
    }

    public async Task CreateProductAsync(IEnumerable<Product> products)
    {
        const string sql = "insert into products (Name, Price, Stock) values (@name, @price, @stock)";
        await ExecuteAsync(sql, products);
    }

    public async Task<bool> UpdateProductAsync(IEnumerable<Product> products)
    {
        const string sql = "update products set Name = @name, Price = @price, Stock = @stock where id = ANY(@ids)";
        var affected = await ExecuteAsync(sql, products);
        return affected > 0;
    }

    public async Task<bool> DeleteProductAsync(IEnumerable<int> productIds)
    {
        if (!productIds.Any())
        {
            return false;
        }
        const string sql = "delete from products where id = ANY(@ids)";
        var affected = await ExecuteAsync(sql, productIds);
        return affected > 0;
    }
}
