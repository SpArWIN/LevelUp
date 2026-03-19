namespace Shared.Models;

public sealed class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = "Pending";
}
