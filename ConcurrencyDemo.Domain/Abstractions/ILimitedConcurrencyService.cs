using ConcurrencyDemo.Domain.Models;

namespace ConcurrencyDemo.Domain.Abstractions;

/// <summary>
/// Сервис ограничения.
/// </summary>
public interface ILimitedConcurrencyService
{
    /// <summary>
    /// Начать ограничение.
    /// </summary>
    /// <param name="taskCount">Количество тасок.</param>
    /// <param name="maxConcurrency">Максимальное количество.</param>
    /// <param name="ct"><see cref="CancellationToken"/>.</param>
    /// <returns><see cref="LimitedConcurrencyResult"/>.</returns>
    Task<LimitedConcurrencyResult> ExecuteAsync(int taskCount, int maxConcurrency, CancellationToken ct);
}