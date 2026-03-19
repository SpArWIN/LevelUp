using Shared.Database;

namespace PlpgSQL_Basic.Transactions.Demo;

public sealed class TransactionDemo
{
    private readonly IDbConnectionFactory _factory;

    public TransactionDemo(IDbConnectionFactory factory)
    {
        _factory = factory;
    }


}
