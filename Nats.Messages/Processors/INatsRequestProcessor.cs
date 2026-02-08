using Nats.Messages.Messages;

namespace Nats.Messages.Processors;

public interface INatsRequestProcessor<in TRequest, TResponse>
    where TRequest : BalykinMessageBase
    where TResponse : BalykinMessageBase
{
    /// <summary>
    /// Обработать запрос.
    /// </summary>
    /// <param name="request">Запрос.</param>
    /// <param name="ct"><see cref="CancellationToken"/>.</param>
    /// <returns>Ответ.</returns>
    Task<TResponse> ProcessAsync(TRequest request, CancellationToken ct = default);
}