using ConcurrencyDemo.Domain.Enum;

namespace ConcurrencyDemo.Domain.Models;

/// <summary>
/// Результат единичного выполнения.
/// </summary>
public sealed class SingleLimitedTaskResult
{
    public SingleLimitedTaskResult(LimitedTaskStatus status, string? details = null)
    {
        Status = status;
        Details = details;
    }

    public LimitedTaskStatus Status { get; }
    public string? Details { get; }
}