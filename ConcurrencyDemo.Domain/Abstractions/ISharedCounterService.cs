using ConcurrencyDemo.Domain.Enum;

namespace ConcurrencyDemo.Domain.Abstractions;

/// <summary>
/// Сервис счётчиков.
/// </summary>
public interface ISharedCounterService
{
    /// <summary>
    /// Сбросить результат..
    /// </summary>
    void ResetResult();

    /// <summary>
    /// Получить значение счётчика.
    /// </summary>
    /// <returns>Число.</returns>
   int GetCounterValue();
    
    /// <summary>
    /// Увеличить значение на основании стратегии синхронизации.
    /// </summary>
    /// <param name="syncStrategy"><see cref="SyncStrategy"/>.</param>
    int  Increment(SyncStrategy syncStrategy);
}