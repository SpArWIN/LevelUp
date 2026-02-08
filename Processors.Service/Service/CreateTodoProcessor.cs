using Nats.Messages.Client;
using Nats.Messages.Messages.Contracts.Tasks;
using Nats.Messages.Processors;
using Nats.Messages.Subjects;
using Serilog;
using ILogger = Serilog.ILogger;

namespace Processors.Service.Service;

public sealed class CreateTodoProcessor : INatsRequestProcessor<CreateTodoRequest, CreateTodoResponse>
{
    private readonly INatsClient _natsClient;

    private static readonly ILogger Logger = Log.ForContext<CreateTodoProcessor>();
    
    public CreateTodoProcessor(INatsClient natsClient)
    {
        _natsClient = natsClient;
    }

    /// <inheritdoc />
    public async Task<CreateTodoResponse> ProcessAsync(CreateTodoRequest request, CancellationToken ct = default)
    {
        Logger.Information("Processing CreateTodoRequest {@Request}", request);

        var id = Guid.NewGuid().ToString("N");

        await _natsClient.PublishAsync(
            Subjects.TasksEventCreated,
            new TodoCreatedEvent
            {
                TodoId = id,
                Title = request.Title,
            },
            ct);

        Logger.Information("Published TodoCreatedEvent with TodoId {TodoId}", id);

        return new CreateTodoResponse()
        {
            TodoId = id,
        };
    }
}