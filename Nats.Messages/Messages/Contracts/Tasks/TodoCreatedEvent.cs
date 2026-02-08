using ProtoBuf;

namespace Nats.Messages.Messages.Contracts.Tasks;

/// <summary>
/// Событие создания.
/// </summary>
[ProtoContract]
public class TodoCreatedEvent: BalykinMessageBase
{

    [ProtoMember(1)]
    public string TodoId { get; set; } 


    [ProtoMember(2)]
    public string Title { get; set; }
}