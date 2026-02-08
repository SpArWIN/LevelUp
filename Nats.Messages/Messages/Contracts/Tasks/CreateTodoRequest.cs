using ProtoBuf;
namespace Nats.Messages.Messages.Contracts.Tasks;

/// <summary>
/// Запрос на создание таски.
/// </summary>
[ProtoContract]
public class CreateTodoRequest : BalykinMessageBase
{
    [ProtoMember(1)]
    public string Title { get; set; }
    
    [ProtoMember(2)]
    public string? Description { get; set; }
}