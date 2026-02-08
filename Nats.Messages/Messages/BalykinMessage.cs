using Nats.Messages.Based;
using Nats.Messages.Messages.Contracts.Tasks;
using ProtoBuf;

namespace Nats.Messages.Messages;

/// <summary>
/// Базовое сообщение.
/// </summary>
[ProtoContract]
[ProtoInclude(100, typeof(CreateTodoRequest))]
[ProtoInclude(101, typeof(CreateTodoResponse))]
[ProtoInclude(102, typeof(TodoCreatedEvent))]
public abstract class BalykinMessageBase : IBalykinMessage
{
    /// <summary>
    /// Уникальный идентификатор сообщения
    /// </summary>
    [ProtoMember(1)]
    public string MessageId { get; init; } = Guid.NewGuid().ToString("N");

    /// <summary>
    /// Время создания сообщения в UTC.
    /// </summary>
    [ProtoMember(2)]
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}