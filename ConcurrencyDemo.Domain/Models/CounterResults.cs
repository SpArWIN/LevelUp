using ConcurrencyDemo.Domain.Enum;

namespace ConcurrencyDemo.Domain.Models;

public sealed class CounterResults
{
    
    public CounterResults(int finalValue, int iterationsCount, SyncStrategy strategy)
    {
        FinalValue = finalValue;
        IterationsCount = iterationsCount;
        Strategy = strategy;
    }

    /// <summary>
    /// Финальное значение.
    /// </summary>
    public int FinalValue { get; }
    
    /// <summary>
    /// Итерация.
    /// </summary>
    public int IterationsCount { get; }
    
    /// <summary>
    /// Стратегия работы.
    /// </summary>
    public SyncStrategy Strategy { get; }
}