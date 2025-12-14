using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Enum;

namespace ConcurrencyDemo.Application.Service;

/// <inheritdoc />
public sealed class SharedCounterService : ISharedCounterService
{
    private int _counter;
    private readonly object _lockObject = new();
    private readonly Mutex _mutex = new(false, nameof(SharedCounterService));
    private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
    
    /// <inheritdoc />
    public void ResetResult()
   => Interlocked.Exchange(ref _counter, 0);

    /// <inheritdoc />
    public int GetCounterValue() => Volatile.Read(ref _counter);


    /// <inheritdoc />
    public int Increment(SyncStrategy syncStrategy)
    {
        return syncStrategy switch
        {
            SyncStrategy.None => UnsafeIncrement(),
            SyncStrategy.Interlocked => IncrementInterLocked(),
            SyncStrategy.Lock => SafeLockIncrement(),
            SyncStrategy.Mutex => SafeMutexIncrement(),
            SyncStrategy.Semaphore => SafeSemaphoreIncrement(),
            _ => throw new ArgumentOutOfRangeException(nameof(syncStrategy), syncStrategy, null)
        };
    }

    private int SafeLockIncrement()
    {
        lock (_lockObject)
        {
            return IncrementInterLocked();
        }
    }

    private int SafeSemaphoreIncrement()
    {
        if (_semaphoreSlim.Wait(5000))
        {
            try
            {
                return Interlocked.Increment(ref _counter);
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }
        throw new TimeoutException("Semaphore timeout");
    }

    private int SafeMutexIncrement()
    {
        if (_mutex.WaitOne(5000))
        {
            try
            {
                return IncrementInterLocked();
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }
        throw new TimeoutException("Mutex timeout");
    }
    
    /// <summary>
    /// Плохой пример для демонстрации гонки.
    /// </summary>
    /// <returns></returns>
    private int UnsafeIncrement() => ++_counter;
    
    private int IncrementInterLocked() => Interlocked.Increment(ref _counter);
}

