using NATS.Client.JetStream.Models;
using Nats.Messages.Based;
using Nats.Messages.Messages;

namespace Nats.Messages.Client;

/// <summary>
/// Клиент NAts.
/// </summary>
public interface INatsClient
{
    /// <summary>
    /// Публикует сообщение в указанный subject.
    /// </summary>
    /// <typeparam name="T">Тип сообщения.</typeparam>
    /// <param name="subject">Subject публикации.</param>
    /// <param name="message">Сообщение.</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/>.</param>
    Task PublishAsync<T>(
        string subject, 
        T message, 
        CancellationToken cancellationToken = default) 
        where T : BalykinMessageBase;
    
    
    /// <summary>
    /// О тправляет запрос и ожидает ответ.
    /// </summary>
    /// <typeparam name="TRequest">Тип запроса.</typeparam>
    /// <typeparam name="TResponse">Тип ответа.</typeparam>
    /// <param name="subject">Subject запроса.</param>
    /// <param name="request">Тело запроса.</param>
    /// <param name="timeout">Таймаут ожидания ответа.</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/>.</param>
    /// <returns>Ответное сообщение.</returns>
    Task<TResponse> RequestAsync<TRequest, TResponse>(
        string subject,
        TRequest request,
        TimeSpan timeout,
        CancellationToken cancellationToken = default
        )
    where TRequest : IBalykinMessage
    where TResponse : IBalykinMessage;

    /// <summary>
    /// Подписывается на  JetStream как durable consumer и выдает поток сообщений.
    /// </summary>
    /// <typeparam name="T">Тип тела сообщения.</typeparam>
    /// <param name="subjectFilter">пример ,tasks.evt.*).</param>
    /// <param name="streamName">Имя stream.</param>
    /// <param name="durableConsumer">Имя durable consumer.</param>
    /// <param name="consumerConfig">Конфигурация консьюмера если нужна.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Поток сообщений.</returns>
    IObservable<NatsMessage<T>> ObserveJetStream<T>(
        string subjectFilter,
        string streamName,
        string durableConsumer,
        ConsumerConfig? consumerConfig = null,
        CancellationToken cancellationToken = default
        )
    where T : IBalykinMessage;
    
    /// <summary>
    /// Передача потока - как Pull.
    /// </summary>
    /// <param name="subject">Тема.</param>
    /// <typeparam name="TMessage">Тип.</typeparam>
    /// <returns>Поток сообщений.</returns>
    IObservable<NatsMessage<TMessage>> Observe<TMessage>(string subject)
        where TMessage : IBalykinMessage;
    
    /// <summary>
    /// Гарантирует наличие stream для JetStream.
    /// </summary>
    Task EnsureStreamAsync(string streamName,
        string subjects, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Гарантирует наличие durable consumer для JetStream.
    /// </summary>
    Task EnsureDurableConsumerAsync(
        string streamName,
        string durableName,
        string filterSubject,
        CancellationToken cancellationToken = default);
}