using System.Runtime.Serialization;
using ProtoBuf;

namespace Nats.Messages.Messages.Contracts.Tasks;

/// <summary>
/// Ответ на создание.
/// </summary>
[DataContract]
public class CreateTodoResponse: BalykinMessageBase
{
    /// <summary>
    /// Идентификатор созданной задачи.
    /// </summary>
    [ProtoMember(1)]
    public string TodoId { get; set; }
}