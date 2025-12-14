using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Enum;
using ConcurrencyDemo.Domain.Models;

namespace ConcurrencyDemo.Application.UseCase;

public sealed class CounterDemoUseCase
{
    private readonly ISharedCounterService _sharedCounterService;

    public CounterDemoUseCase(ISharedCounterService sharedCounterService)
    {
        _sharedCounterService = sharedCounterService;
    }
    
    /// <summary>
    /// Начать демонстрацию.
    /// </summary>
    /// <param name="strategy"><see cref="SyncStrategy"/>.</param>
    /// <param name="iterations">Количество итераций.</param>
    /// <returns><see cref="CounterResults"/>.</returns>
    public CounterResults RunDemo(SyncStrategy strategy, int iterations)
    {
        _sharedCounterService.ResetResult();
        // Чтобы показать возможность гонки, вместо класса Parallel.for
     //   Parallel.For(0, iterations, i => _sharedCounterService.Increment(strategy));
     var tasks = Enumerable.Range(0, iterations)
         .Select(_ => Task.Run(() => _sharedCounterService.Increment(strategy)))
         .ToArray();
        Task.WaitAll(tasks);
        var finalValue = _sharedCounterService.GetCounterValue();
        return new CounterResults(finalValue, iterations, strategy);
    }
    
    
}