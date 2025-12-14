namespace ConcurrencyDemo.Domain.Enum;

public enum LimitedTaskStatus
{
    Started = 0,
    
    Completed = 1,
    
    Timeout = 2,
    
    Failed = 3,
    
    Cancelled = 4
}