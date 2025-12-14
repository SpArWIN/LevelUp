namespace ConcurrencyDemo.Domain.Models;

/// <summary>
/// Ограничения лимитов.
/// </summary>
public sealed class LimitedConcurrencyResult
{
    
    public LimitedConcurrencyResult(int requestedTasks, int completedTasks, int maxConcurrency)
    {
        RequestedTasks = requestedTasks;
        CompletedTasks = completedTasks;
        MaxConcurrency = maxConcurrency;
    }
    
    /// <summary>
    /// Количество запросов.
    /// </summary>
    public int RequestedTasks { get; }
    
    /// <summary>
    /// Количество выполняемых тасок.
    /// </summary>
    public int CompletedTasks { get; }
    
    /// <summary>
    /// Максимальное количество.
    /// </summary>
    public int MaxConcurrency { get; }
}