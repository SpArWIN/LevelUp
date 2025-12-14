using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Enum;
using ConcurrencyDemo.Domain.Models;
using Microsoft.Extensions.Logging;

namespace ConcurrencyDemo.Application.Service;

/// <inheritdoc />
public sealed class LimitedConcurrencyService(ILogger<LimitedConcurrencyService> logger) : ILimitedConcurrencyService
{
    /// <inheritdoc />
    public async Task<LimitedConcurrencyResult> ExecuteAsync(int taskCount, int maxConcurrency, CancellationToken ct)
    {
        var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
        logger.LogInformation("Starting {TaskCount} tasks with max {MaxConcurrency} concurrency",
            taskCount, maxConcurrency);
        var tasks = Enumerable.Range(0, taskCount)
            .Select(x => ExecutesAsync(x,semaphore, ct))
            .ToArray();
        var results = await Task.WhenAll(tasks);
        var completed = results.Count(r => r.Status == LimitedTaskStatus.Completed);
        logger.LogInformation("Completed: {Completed}/{Total} tasks", completed, taskCount);
        return new LimitedConcurrencyResult(taskCount, completed, semaphore.CurrentCount);
    }

    private async Task<SingleLimitedTaskResult> ExecutesAsync(int taskId, SemaphoreSlim semaphoreSlim, CancellationToken ct)
    {
        try
        {
            logger.LogDebug("Task {TaskId}: Waiting for semaphore slot...", taskId);
            if (!await semaphoreSlim.WaitAsync(TimeSpan.FromSeconds(10), ct))
            {
                logger.LogDebug("Task {TaskId}: Semaphore acquired", taskId);
                return new SingleLimitedTaskResult(LimitedTaskStatus.Timeout,
                    $"Task {taskId}: Semaphore timeout");
            }

            logger.LogInformation("Task {TaskId}: STARTED (Active slots: {ActiveCount})",
                taskId, semaphoreSlim.CurrentCount);
            await Task.Delay(800, ct);

            logger.LogInformation("Task {TaskId}: Work completed successfully", taskId);

            return new SingleLimitedTaskResult(LimitedTaskStatus.Completed,
                $"Task {taskId}: Work completed successfully");
        }
        catch (Exception e)
        {
            return new SingleLimitedTaskResult(LimitedTaskStatus.Failed,
                $"Task {taskId}: {e.Message}");
        }
        finally
        {
            semaphoreSlim.Release();
            logger.LogDebug("Task {TaskId}: Slot released", taskId);
        }
    }
}