using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Models;

namespace ConcurrencyDemo.Application.UseCase;

public sealed class LimitedConcurrencyUseCase
{
    private readonly ILimitedConcurrencyService _limitedService;

    public LimitedConcurrencyUseCase(ILimitedConcurrencyService limitedService)
    {
        _limitedService = limitedService;
    }

    public async Task<LimitedConcurrencyResult> RunLimitedOperationsAsync(int taskCount, int maxCount,
        CancellationToken cancellationToken = default)
    => await _limitedService.ExecuteAsync(taskCount, maxCount, cancellationToken);
    
}