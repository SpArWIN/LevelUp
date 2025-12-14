using ConcurrencyDemo.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace ConcurrencyDemo.Service.Apis;

/// <summary>
/// Контроллер DeadLock, Для примера демонстрации.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class DeadlockController : ControllerBase
{
    private readonly DeadlockDemoUseCase _deadlockUseCase;
    private readonly ILogger<DeadlockController> _logger;

    public DeadlockController(DeadlockDemoUseCase deadlockUseCase, ILogger<DeadlockController> logger)
    {
        _deadlockUseCase = deadlockUseCase;
        _logger = logger;
    }
    
    /// <summary>
    ///  Запустить DEADLOCK (осторожно)
    /// </summary>
    [HttpPost("deadlock")]
    public async Task<IActionResult> StartDeadlockAsync([FromQuery] int timeoutSeconds = 10)
    {
        try
        {
            _logger.LogWarning("🚨 Starting DEADLOCK demo (timeout: {Timeout}s)", timeoutSeconds);
            
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            await _deadlockUseCase.RunDeadLockAsync(cts.Token);
            
            return Ok(new { Message = "DEADLOCK demo completed (should hang!)" });
        }
        catch (OperationCanceledException)
        {
            return Ok(new { Message = "DEADLOCK detected - cancelled by timeout" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Deadlock demo failed");
            return StatusCode(500, $"DEADLOCK demo error: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Запустить безопасный доступ к ресурсам
    /// </summary>
    [HttpPost("safe")]
    public async Task<IActionResult> StartSafeDeadlockAsync()
    {
        try
        {
            _logger.LogInformation(" Starting SAFE deadlock demo");
            await _deadlockUseCase.RunSafeDeadlockDemoAsync();
            return Ok(new { Message = "SAFE demo completed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Safe deadlock demo failed");
            return StatusCode(500, $"Safe demo failed: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Тест одного безопасного доступа
    /// </summary>
    [HttpGet("safe-access/{operationId}")]
    public IActionResult SingleSafeAccess(string operationId)
    {
        var result = _deadlockUseCase.RunSingleSafeAccess(operationId);
        return Ok(result);
    }
}