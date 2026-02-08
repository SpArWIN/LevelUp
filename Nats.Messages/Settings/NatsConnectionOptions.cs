namespace Nats.Messages.Settings;

public class NatsConnectionOptions
{
    /// <summary>
    /// Путь  NATS сервера  nats://localhost:4222).
    /// </summary>
    public required string Broker { get; set; }
    
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public string? ClientId { get; set; }
    
    /// <summary>
    /// Имя JetStream Stream, куда пишем события задач.
    /// </summary>
    public string TasksStreamName { get; init; } = "TASKS";
    
}