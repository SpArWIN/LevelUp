namespace PlpgSQL_Basic.Models.View;

/// <summary>
/// Модель представления пользовательского заказа.
/// </summary>
public sealed class UserOrderSummary
{
    public int UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int TotalOrders { get; init; }

    public decimal TotalSpent { get; init; }

    public DateTime? LastOrderDate { get; init; }
}
