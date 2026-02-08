using Command.Service.Service;
using Microsoft.AspNetCore.Mvc;

namespace Command.Service.Controllers;

[ApiController]
[Route("api/todo-demo")]
public class TodoCommandController : ControllerBase
{
    private readonly ICommandService _commandService;

    public TodoCommandController(ICommandService commandService)
    {
        _commandService = commandService;
    }

    /// <summary>
    /// Запускает демо-поток: команда -> обработка -> событие.
    /// </summary>
    [HttpPost("run")]
    public async Task<IActionResult> Run(CancellationToken cancellationToken)
    {
        await _commandService.ExecuteAsync(cancellationToken);
        return Ok();
    }
    
    [HttpPost("monitor/start")]
    public IActionResult StartMonitor()
    {
        _commandService.Start();
        return Ok(" Monitoring started");
    }
}

