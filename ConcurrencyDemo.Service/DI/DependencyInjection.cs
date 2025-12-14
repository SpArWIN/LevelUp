using ConcurrencyDemo.Application.Service;
using ConcurrencyDemo.Application.UseCase;
using ConcurrencyDemo.Domain.Abstractions;

namespace ConcurrencyDemo.Service.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ISharedCounterService, SharedCounterService>();
        services.AddSingleton<IDeadLockService, DeadlockService>();
        services.AddSingleton<ILimitedConcurrencyService>(sp => 
            new LimitedConcurrencyService(
                sp.GetRequiredService<ILogger<LimitedConcurrencyService>>()));
        
        services.AddScoped<CounterDemoUseCase>();
        services.AddScoped<DeadlockDemoUseCase>();
        services.AddScoped<LimitedConcurrencyUseCase>();
        return services;
    }
}