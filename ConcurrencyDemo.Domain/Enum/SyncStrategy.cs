using System.Text.Json.Serialization;

namespace ConcurrencyDemo.Domain.Enum;

/// <summary>
/// Стратегия синхронизации.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))] 
public enum SyncStrategy
{
    /// <summary>
    /// Нет стратегии.
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Блокировка.
    /// </summary>
    Lock = 1,
    
    /// <summary>
    /// Использование Mutex.
    /// </summary>
    Mutex = 2,
    
    /// <summary>
    /// Семафоры.
    /// </summary>
    Semaphore = 3,
    
    /// <summary>
    /// Доступ с помощью класса.
    /// </summary>
    Interlocked = 4,
}