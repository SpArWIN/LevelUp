using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Models;

namespace ConcurrencyDemo.Application.UseCase;

public sealed class DeadlockDemoUseCase
{
    private readonly IDeadLockService _deadLockService;

    public DeadlockDemoUseCase(IDeadLockService deadLockService)
    {
        _deadLockService = deadLockService;
    }
    
    public async Task RunDeadLockAsync(CancellationToken cancellationToken = default)
    {
        await _deadLockService.StartDeadLock(cancellationToken);
    }
    
    public async Task RunSafeDeadlockDemoAsync(CancellationToken ct = default)
    {
        await _deadLockService.StartDeadLockSafe(ct);
    }
    
    public DeadLockResult RunSingleSafeAccess(string operationId)
    {
        return _deadLockService.AccessResourcesSafely(operationId);
    }
    
}