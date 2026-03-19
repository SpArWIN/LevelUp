using Dapper;
using PlpgSQL_Basic.Models.View;
using Shared.Database;

namespace PlpgSQL_Basic.View.Demo;
/// <summary>
/// Примеры представлений.
/// </summary>
public sealed class ViewExamples
{
    private readonly IDbConnectionFactory _dbFactory;

    public ViewExamples(IDbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateUserOrderViewsAsync()
    {
        using var connection = _dbFactory.CreateConnection();

        var sql = """

                              CREATE OR REPLACE VIEW user_orders_summary AS
                              SELECT 
                                  u.id as user_id,
                                  u.username,
                                  u.email,
                                  COUNT(o.id) as TotalOrders,
                                  COALESCE(SUM(o.amount), 0) as TotalSpent,
                                  MAX(o.order_date) as LastOrderDate,
                              FROM users u
                              LEFT JOIN orders o ON u.id = o.user_id
                              GROUP BY u.id, u.username, u.email;
                          
                  """;
        await connection.ExecuteAsync(sql);
    }

    public async Task<IEnumerable<UserOrderSummary>> GetUserOrderSummariesAsync()
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM user_order_summary ORDER BY TotalSpent DESC;";
        return await connection.QueryAsync<UserOrderSummary>(sql);
    }
}
