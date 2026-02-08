namespace Nats.Messages.Settings;

/// <summary>
/// Настройки JetStream.
/// </summary>
public sealed class NatsJetStreamOptions
{
    /// <summary>
    /// Имя stream для событий.
    /// </summary>
    public string TodoEventsStream { get; set; } = "TODO_EVENTS";

    /// <summary>
    /// Durable consumer для события TodoCreated.
    /// </summary>
    public string TodoCreatedDurableConsumer { get; set; } = "TODO_CREATED_DURABLE";
}