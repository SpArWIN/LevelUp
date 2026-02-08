using Nats.Messages.Based;

namespace Nats.Messages.Messages;

/// <summary>
/// Сообщение в NATS.
/// </summary>
/// <typeparam name="TMessage">Тип сообщения.</typeparam>
public sealed class NatsMessage<TMessage>
where TMessage : IBalykinMessage
{
    public TMessage Body { get; set; }
    
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public string? ClientId { get; set; }
    
    /// <summary>
    /// Нет ответа. - true, есть ответ, false.
    /// </summary>
    public bool IsNoResponders { get; init; }
    
    /// <summary>
    /// Subject в который следует слать ответ.
    /// </summary>
    public string? Reply { get; init; }
    
    /// <summary>
    /// Откуда пришло сообщение.
    /// </summary>
    public string Subject { get; init; }
}