using ConcurrencyDemo.Application.UseCase;
using ConcurrencyDemo.Domain.Abstractions;
using ConcurrencyDemo.Domain.Enum;
using Microsoft.AspNetCore.Mvc;

namespace ConcurrencyDemo.Service.Apis;

/// <summary>
/// Контроллер счёткиков.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CounterController : ControllerBase
{
    private readonly CounterDemoUseCase _counterUseCase;
    private readonly ILogger<CounterController> _logger;

    public CounterController(CounterDemoUseCase counterUseCase, ILogger<CounterController> logger)
    {
        _counterUseCase = counterUseCase;
        _logger = logger;
    }
    
    /// <summary>
    /// Демонстрация гонки при использовании стратегий и их отсутствий.
    /// </summary>
    /// <param name="strategy"><see cref="SyncStrategy"/>.</param>
    /// <param name="iterations">Количество итераций.</param>
    /// <returns></returns>
    [HttpGet("Run")]
    public IActionResult Run([FromQuery] SyncStrategy strategy, [FromQuery] int iterations = 1000)
    {
        try
        {
            _logger.LogInformation("Counter demo: {Strategy}, iterations: {Iterations}", strategy, iterations);
            var result = _counterUseCase.RunDemo(strategy, iterations);
            var successRate = (double)result.FinalValue / result.IterationsCount * 100;
            _logger.LogInformation("Result: {FinalValue}/{Iterations} ({SuccessRate:F2}%)", 
                result.FinalValue, result.IterationsCount, successRate);
        
            return Ok(new
            {
                result.Strategy,
                result.IterationsCount,
                result.FinalValue,
                SuccessRate = $"{successRate:F2}%"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Counter demo failed");
            return StatusCode(500, $"Demo failed: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Получить текущее значение общего счётчика
    /// </summary>
    [HttpGet("GetCounter")]
    public IActionResult GetCounterValue([FromServices] ISharedCounterService counterService)
    {
        var value = counterService.GetCounterValue();
        return Ok(new { Value = value });
    }
    
    /// <summary>
    /// Сбросить счётчик для нового теста
    /// </summary>
    [HttpPost("reset")]
    public IActionResult ResetCounter([FromServices] ISharedCounterService counterService)
    {
        counterService.ResetResult();
        return Ok(new { Message = "Counter reset to 0" });
    }
  
}