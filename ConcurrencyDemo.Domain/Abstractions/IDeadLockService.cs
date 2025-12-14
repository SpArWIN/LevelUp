using ConcurrencyDemo.Domain.Models;

namespace ConcurrencyDemo.Domain.Abstractions;

/// <summary>
/// Сервис блокировки элементов.
/// </summary>
public interface IDeadLockService
{
    /// <summary>
    /// Начать блокировку.
    /// </summary>
    Task StartDeadLock(CancellationToken cancellationToken);
    
    /// <summary>
    /// Начать блокировку с безопасным доступом.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task StartDeadLockSafe(CancellationToken cancellationToken);
    
    /// <summary>
    /// Дать доступ к ресурсам.
    /// </summary>
    /// <param name="operationId">Идентификатор операции.</param>
    /// <returns></returns>
    DeadLockResult AccessResourcesSafely(string operationId);
}