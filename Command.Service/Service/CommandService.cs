using System.Reactive.Disposables;
using Microsoft.Extensions.Options;
using Nats.Messages.Client;
using Nats.Messages.Messages.Contracts.Tasks;
using Nats.Messages.Settings;
using Nats.Messages.Subjects;
using Serilog;
using ILogger = Serilog.ILogger;

namespace Command.Service.Service;

public sealed class CommandService : ICommandService, IDisposable
{
    private readonly INatsClient _nats;
    private CompositeDisposable? _disposables;
    private readonly NatsJetStreamOptions _jetStreamOptions;
    private static readonly ILogger Logger = Log.ForContext<CommandService>();

    public CommandService(INatsClient nats, IOptions<NatsJetStreamOptions> jetStreamOptions)
    {
        _nats = nats;
        _jetStreamOptions = jetStreamOptions.Value; 
    }

    
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Logger.Information("Start {Method}", nameof(ExecuteAsync));

        var request = new CreateTodoRequest()
        {
            Title = "Test task",
            Description = "Создан из сервиса команд",
        };

        Logger.Information("Sending CreateTodoRequest {@Request}", request);

        var response = await _nats.RequestAsync<CreateTodoRequest, CreateTodoResponse>(
            Subjects.TaskCommandCreate,
            request,
            TimeSpan.FromMinutes(2),
            cancellationToken
        );

        Logger.Information("Received CreateTodoResponse {@Response}", response);
    }

    public void Start(CancellationToken cancellationToken = default)
    {
        if (_disposables is not null)
        {
            Logger.Warning("Monitoring was started");
            return;
        }
        Logger.Information("Start JetSteamMonitoring {Method}", nameof(Start));
        _disposables = new CompositeDisposable();

        var subscription =
            _nats.Observe<TodoCreatedEvent>(Subjects.TasksEventCreated)
                .Subscribe(evt =>
                {
                    Logger.Information(" PUSH: {TodoId}", evt.Body.TodoId);
                });
        _disposables.Add(subscription);
    }

    public void Dispose()
    {
        _disposables?.Dispose();
        _disposables = null;
    }
}