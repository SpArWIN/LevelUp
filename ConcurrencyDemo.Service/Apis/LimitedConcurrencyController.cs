using ConcurrencyDemo.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace ConcurrencyDemo.Service.Apis;

[ApiController]
[Route("api/[controller]")]
public sealed class LimitedConcurrencyController : ControllerBase
{
    private readonly LimitedConcurrencyUseCase _limitedUseCase;
    private readonly ILogger<LimitedConcurrencyController> _logger;

    public LimitedConcurrencyController(LimitedConcurrencyUseCase limitedUseCase, ILogger<LimitedConcurrencyController> logger)
    {
        _limitedUseCase = limitedUseCase;
        _logger = logger;
    }
    
    /// <summary>
    /// Запустить ограниченный параллелизм (3 задачи одновременно)
    /// </summary>
    [HttpPost("run")]
    public async Task<IActionResult> RunLimitedDemoAsync(
        [FromQuery] int taskCount = 10,
        [FromQuery] int timeoutSeconds = 30,
        [FromQuery] int maxConcurrency = 3
        )
    {
        try
        {
            _logger.LogInformation("Limited concurrency demo: {TaskCount} tasks (max 3 parallel)", taskCount);
            
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            var result = await _limitedUseCase.RunLimitedOperationsAsync(taskCount,maxConcurrency, cts.Token);
            
            return Ok(new
            {
                result.RequestedTasks,
                result.CompletedTasks,
                result.MaxConcurrency,
                SuccessRate = $"{(double)result.CompletedTasks / result.RequestedTasks * 100:F1}%"
            });
        }
        catch (OperationCanceledException)
        {
            return StatusCode(408, "Demo cancelled by timeout");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Limited concurrency demo failed");
            return StatusCode(500, $"Demo failed: {ex.Message}");
        }
    }
}