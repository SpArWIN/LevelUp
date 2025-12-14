namespace ConcurrencyDemo.Domain.Enum;

/// <summary>
/// Статусы локов.
/// </summary>
public enum DeadLockStatus
{
    None = 0,
    
    Started = 1,
    
    TimeOut = 2,
    
    Failed = 3,
    
    Completed = 4
}