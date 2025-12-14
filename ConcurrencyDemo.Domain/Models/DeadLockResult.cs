using ConcurrencyDemo.Domain.Enum;

namespace ConcurrencyDemo.Domain.Models;

/// <summary>
/// Результат DeadLock
/// </summary>
public sealed class DeadLockResult
{
    public DeadLockResult(DeadLockStatus status, string? details)
    {
        Status = status;
        Details = details;
    }
    
    public DeadLockStatus Status { get; set; }
    
    public string? Details { get; set; }
}