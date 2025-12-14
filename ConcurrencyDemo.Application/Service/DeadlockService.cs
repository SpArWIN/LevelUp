using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Enum;
using ConcurrencyDemo.Domain.Models;
using Microsoft.Extensions.Logging;

namespace ConcurrencyDemo.Application.Service;

/// <inheritdoc />
public sealed class DeadlockService : IDeadLockService
{
    private readonly object _resourceA = new();
    private readonly object _resourceB = new();
    private readonly ILogger<DeadlockService> _logger;

    public DeadlockService(ILogger<DeadlockService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task StartDeadLock(CancellationToken cancellationToken)
    {
       _logger.LogInformation("Starting deadlock");
       var result = new DeadLockResult(DeadLockStatus.Started, "Starting deadlock");
       var task1 = Task.Run(async () =>
       {
           _logger.LogWarning("Task1: LockA → waiting LockB...");
           lock (_resourceA)
           {
               Thread.Sleep(1000);
               lock (_resourceB)
               {
                   _logger.LogInformation("Task1: Both locks (never reaches)");
               }
           }
       }, cancellationToken);
       
       var task2 = Task.Run(async () =>
       {
           _logger.LogWarning("Task2: LockB → waiting LockA...");
            
           lock (_resourceB)
           {
               Thread.Sleep(100);
               lock (_resourceA) 
               {
                   _logger.LogInformation("Task2: Both locks (never reaches)");
               }
           }
       }, cancellationToken);
       
       
       await Task.WhenAny(task1, task2);
       result.Status = DeadLockStatus.Failed;
       result.Details = "DeadLock detected! One task hangs forever";
       _logger.LogError("💀 DEADLOCK result: {Status}", result.Status);
    }

    /// <inheritdoc />
    public async Task StartDeadLockSafe(CancellationToken cancellationToken)
    {
        _logger.LogInformation("✅ Starting SAFE deadlock demo");
        var tasks = new[]
        {
            Task.Run(() => AccessResourcesSafely("Task1"), cancellationToken),
            Task.Run(() => AccessResourcesSafely("Task2"), cancellationToken)
        };
        
        var results = await Task.WhenAll(tasks);
        var allCompletedTasks = results.Where(r => r.Status == DeadLockStatus.Completed);
        _logger.LogInformation("✅ SAFE result: {Status}", allCompletedTasks);
        
    }

    /// <inheritdoc />
    public DeadLockResult AccessResourcesSafely(string operationId)
    {
        try
        {
            _logger.LogInformation($"Starting deadlock for {operationId}");

            if (!Monitor.TryEnter(_resourceA, TimeSpan.FromSeconds(10)))
            {
                return new DeadLockResult(DeadLockStatus.TimeOut, $"Failed to access deadlock for {operationId}");
            }

            if (!Monitor.TryEnter(_resourceB, TimeSpan.FromSeconds(10)))
            {
                return new DeadLockResult(DeadLockStatus.TimeOut, $"Failed to access deadlock for {operationId}");
            }
            
            _logger.LogInformation("{OperationId}: Both locks acquired", operationId);
            PerFormWork(operationId);
            return new DeadLockResult(DeadLockStatus.Completed,
                $"{operationId}: Success");
            
        }
        catch (Exception ex)
        {
            return new DeadLockResult(DeadLockStatus.Failed, 
                $"{operationId}: {ex.Message}");
        }
        finally
        {
            Monitor.Exit(_resourceA);
            Monitor.Exit(_resourceB);
        }
    }

    // Имитация работы.
    private void PerFormWork(string operationId)
    {
        Thread.Sleep(100);
        _logger.LogInformation("{OperationId}: Work done", operationId);
    }
}