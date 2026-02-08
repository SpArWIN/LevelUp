
using Nats.Messages.Client;
using Nats.Messages.Messages;
using Nats.Messages.Messages.Contracts.Tasks;
using Nats.Messages.Router;
using Nats.Messages.Subjects;
using Nats.Messages.Settings;
using Microsoft.Extensions.Options;
using Serilog;
using ILogger = Serilog.ILogger;

namespace Processors.Service.Service;

/// <summary>
/// Слушатель комманд.
/// </summary>

public class TasksCommandListener : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly INatsClient _nats;
    private readonly NatsRequestRouter<BalykinMessageBase> _router;
    private readonly NatsJetStreamOptions _jetStreamOptions;

    private static readonly ILogger Logger = Log.ForContext<TasksCommandListener>();

    public TasksCommandListener(
        IServiceScopeFactory scopeFactory, 
        INatsClient nats, 
        NatsRequestRouter<BalykinMessageBase> router,
        IOptions<NatsJetStreamOptions> jetStreamOptions)
    {
        _scopeFactory = scopeFactory;
        _nats = nats;
        _router = router;
        _jetStreamOptions = jetStreamOptions.Value;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Logger.Information("Starting {Listener}", nameof(TasksCommandListener));

        
        _ = InitializeJetStreamAsync(stoppingToken);

        _nats.Observe<CreateTodoRequest>(Subjects.TaskCommandCreate)
            .Subscribe(message => OnNext(message, stoppingToken));
        return Task.CompletedTask;
    }

    private void OnNext(NatsMessage<CreateTodoRequest> message, CancellationToken ct)
    {
        Task.Run(async () => await ProcessMessage(message, ct), ct);
    }
    
    private async Task ProcessMessage(NatsMessage<CreateTodoRequest> message, CancellationToken ct)
    {
        Logger.Information("📨 Command: {Subject}", message.Subject);
    
        using var scope = _scopeFactory.CreateScope();
        var response = await _router.ProcessAsync(scope, message.Body, ct);
    
        if (!string.IsNullOrEmpty(message.Reply))
        {
            await _nats.PublishAsync(message.Reply, response, ct);
            Logger.Information("✅ Replied: {Reply}", message.Reply);
        }
    }

    private async Task InitializeJetStreamAsync(CancellationToken stoppingToken)
    {
        try
        {
            await _nats.EnsureStreamAsync(
                _jetStreamOptions.TodoEventsStream,
                Subjects.TasksEventCreated,
                stoppingToken);

            await _nats.EnsureDurableConsumerAsync(
                _jetStreamOptions.TodoEventsStream,
                _jetStreamOptions.TodoCreatedDurableConsumer,
                Subjects.TasksEvtAll,
                stoppingToken);

            Logger.Information(
                "JetStream initialized. Stream={Stream}, Durable={Durable}, Filter={Filter}",
                _jetStreamOptions.TodoEventsStream,
                _jetStreamOptions.TodoCreatedDurableConsumer,
                Subjects.TasksEvtAll);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Failed to initialize JetStream infrastructure.");
            throw;
        }
    }
}