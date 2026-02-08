using System.Reactive.Disposables;
using System.Reactive.Linq;
using Microsoft.Extensions.DependencyInjection;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using Nats.Messages.Based;
using Nats.Messages.Messages;
using Nats.Messages.Settings;

namespace Nats.Messages.Client;

/// <inheritdoc cref="Nats.Messages.Client.INatsClient" />
public sealed class NatsClient: INatsClient, IAsyncDisposable
{
    private readonly NatsConnection _connection;
    private readonly NatsJSContext _jetStreamContext;
    private readonly NatsConnectionOptions _connectionOptions;
    private readonly NatsJetStreamOptions _jetStreamOptions;
    private readonly IServiceProvider _serviceProvider;

    public NatsClient(NatsConnection connection,
        NatsJSContext jetStreamContext,
        NatsConnectionOptions connectionOptions,
        NatsJetStreamOptions jetStreamOptions, IServiceProvider serviceProvider)
    {
        _connection = connection;
        _jetStreamContext = jetStreamContext;
        _connectionOptions = connectionOptions;
        _jetStreamOptions = jetStreamOptions;
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    public async Task PublishAsync<T>(string subject,
        T message,
        CancellationToken cancellationToken = default) where T : BalykinMessageBase
    {
       ArgumentNullException.ThrowIfNull(message);
       var serializer = GetSerializer<T>();
       
       if (subject.StartsWith("tasks."))
       {
           var options = new NatsJSPubOpts
           {
               ExpectedStream = _jetStreamOptions.TodoEventsStream
           };

           await _jetStreamContext.PublishAsync(
               subject,
               message,
               serializer,
               options,
               cancellationToken: cancellationToken);
       }
       else
       {
           await _connection.PublishAsync(
               subject: subject,
               data: message,
               serializer: serializer,
               cancellationToken: cancellationToken);
       }

    }
    /// <inheritdoc />
    public async Task<TResponse> RequestAsync<TRequest, TResponse>(
        string subject, 
        TRequest request, TimeSpan timeout,
        CancellationToken cancellationToken = default) 
        where TRequest : IBalykinMessage 
        where TResponse : IBalykinMessage
    {
        var requestSerializer = GetSerializer<TRequest>();
        var responseSerializer = GetSerializer<TResponse>();
       
            var response = await _connection.RequestAsync(
                subject: subject,
                data: request,
                requestSerializer: requestSerializer,
                replySerializer: responseSerializer,
                replyOpts: new NatsSubOpts { Timeout = timeout },
                cancellationToken: cancellationToken);
            return response.Data;
    }
    

    /// <inheritdoc />
    public IObservable<NatsMessage<T>> ObserveJetStream<T>(
        string subjectFilter,
        string streamName,
        string durableConsumer,
        ConsumerConfig? consumerConfig = null,
        CancellationToken cancellationToken = default) where T : IBalykinMessage
    {
    return Observable.Create<NatsMessage<T>>(async (observer, ct) =>
        {
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, ct);
            var token = linkedCts.Token;

            try
            {
                var consumer = await GetOrCreateConsumerAsync(
                    streamName,
                    durableConsumer,
                    subjectFilter,
                    consumerConfig,
                    token);
                
                var serializer = GetSerializer<T>();
                var consumerOptions = new NatsJSConsumeOpts()
                {
                    MaxMsgs = 100,
                    IdleHeartbeat = TimeSpan.FromSeconds(30)
                };

                await foreach (var message in consumer.ConsumeAsync(
                    serializer: serializer,
                    opts: consumerOptions,
                    cancellationToken: token))
                {
                    if (token.IsCancellationRequested)
                        break;

                    try
                    {
                        var natsMessage = new NatsMessage<T>()
                        {
                            Body = message.Data,
                            Subject = message.Subject,
                            Reply = message.ReplyTo,
                            ClientId = _connectionOptions.ClientId,
                        };
                        observer.OnNext(natsMessage);

                        await message.AckAsync(cancellationToken: token);
                    }
                    catch (Exception ex)
                    {
                        observer.OnError(new InvalidOperationException(
                            $"Failed to process message on subject {message.Subject}", ex));
                        break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
            
            }
            catch (Exception ex)
            {
                observer.OnError(ex);
            }
            finally
            {
                observer.OnCompleted();
            }

            return Disposable.Empty;
        });
       
    }
    

    /// <inheritdoc />
    public IObservable<NatsMessage<TMessage>> Observe<TMessage>(string subject)
        where TMessage : IBalykinMessage
    {
        return Observable.Create<NatsMessage<TMessage>>(async (observer, token) =>
        {
            var serializer = GetSerializer<TMessage>();
            var subscription = _connection.SubscribeAsync(
                subject: subject,
                serializer: serializer,
                cancellationToken: token);
            try
            {
                await foreach (var message in subscription)
                {
                    var natsMessage = new NatsMessage<TMessage>
                    {
                        Body = message.Data!,
                        Subject = message.Subject,
                        Reply = message.ReplyTo,
                        ClientId = _connectionOptions.ClientId
                    };
                    observer.OnNext(natsMessage);
                }

                observer.OnCompleted();
            }
            catch (OperationCanceledException)
            {
                observer.OnCompleted();
            }
            catch (Exception ex)
            {
                observer.OnError(ex);
            }
            
        });
    }
    
    /// <inheritdoc />
    public async Task EnsureStreamAsync(string streamName, string subjects, CancellationToken cancellationToken = default)
    {
        var actualStreamName = GetActualStreamName(streamName);
    
        try
        {
            await EnsureStreamExistsAsync(actualStreamName, subjects, cancellationToken);
        }
        catch (NatsJSException ex) when (IsStreamNotFound(ex))
        {
             CreateStreamConfig(actualStreamName, subjects);
        }
        
    }

    /// <inheritdoc />
    public async Task EnsureDurableConsumerAsync(string streamName, string durableName, string filterSubject,
        CancellationToken cancellationToken = default)
    {
        var actualStreamName = GetActualStreamName(streamName);
        await EnsureStreamExistsAsync(actualStreamName, filterSubject, cancellationToken);
        await CreateOrUpdateConsumerAsync(actualStreamName, durableName, filterSubject, null, cancellationToken);
    }
    

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_jetStreamContext is IAsyncDisposable jetStreamDisposable)
            {
                await jetStreamDisposable.DisposeAsync();
            }
            if (_connection is IAsyncDisposable connectionDisposable)
            {
                await connectionDisposable.DisposeAsync();
            }
            else if (_connection is IDisposable syncDisposable)
            {
                syncDisposable.Dispose();
            }
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }

    private async Task<INatsJSConsumer> CreateOrUpdateConsumerAsync(
        string streamName,
        string durableName,
        string filterSubject,
        ConsumerConfig? consumerConfig = null,
        CancellationToken cancellationToken = default)
    {
    
       var config = consumerConfig ??CreateConsumerConfig(durableName, filterSubject);
        try
        {
            await _jetStreamContext.DeleteConsumerAsync(
                streamName,
                durableName,
                cancellationToken);
           
            var existingConsumer = await _jetStreamContext.GetConsumerAsync(
                streamName,
                durableName,
                cancellationToken);

            var existingConfig = existingConsumer.Info.Config;
            
            var isConfigMatch =
                existingConfig.FilterSubject == config.FilterSubject &&
                existingConfig.DeliverSubject == config.DeliverSubject &&
                existingConfig.DeliverGroup == config.DeliverGroup &&
                existingConfig.DeliverPolicy == config.DeliverPolicy;

            if (isConfigMatch)
            {
                return existingConsumer;
            }
            

            
            return await _jetStreamContext.CreateOrUpdateConsumerAsync(
                streamName,
                config,
                cancellationToken);
        }
        catch (NatsJSException ex) when (IsConsumerNotFound(ex))
        {
            return await _jetStreamContext.CreateOrUpdateConsumerAsync(
                streamName,
                config,
                cancellationToken);
        }
    }
    


    private INatsSerializer<T> GetSerializer<T>() where T : IBalykinMessage
    {
        return _serviceProvider.GetRequiredService<INatsSerializer<T>>();
    }

    private async Task<INatsJSConsumer> GetOrCreateConsumerAsync(
        string streamName,
        string durableConsumer,
        string filterSubject,
        ConsumerConfig? consumerConfig = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _jetStreamContext.GetConsumerAsync(
                streamName,
                durableConsumer,
                cancellationToken);
        }
        catch (NatsJSException ex) when (IsConsumerNotFound(ex))
        {
            await EnsureStreamExistsAsync(streamName, filterSubject, cancellationToken);
            return await CreateOrUpdateConsumerAsync(streamName, durableConsumer, filterSubject, consumerConfig , cancellationToken);
        }
    }
    
    private bool IsNotFoundError(Exception ex, string entityType)
    {
        if (ex is not NatsJSException jsEx) 
            return false;
            
        var message = jsEx.Message.ToLowerInvariant();
        return message.Contains("404") ||
               message.Contains("not found") ||
               message.Contains($"no such {entityType}") ||
               message.Contains($"{entityType} does not exist") ||
               message.Contains("10059"); 
    }
    

    private string GetActualStreamName(string? streamName)
    {
        return string.IsNullOrEmpty(streamName)
            ? _jetStreamOptions.TodoEventsStream
            : streamName;
    }
    
    
    private async Task EnsureStreamExistsAsync(string streamName, string subjectPattern, CancellationToken ct)
    {
        var config = CreateStreamConfig(streamName, subjectPattern);
    
        try 
        {
            await _jetStreamContext.GetStreamAsync(streamName, cancellationToken:ct);
        }
        catch (NatsJSException ex) when (IsStreamNotFound(ex))
        {
            await _jetStreamContext.CreateOrUpdateStreamAsync(config, ct);
        }
        catch (NatsJSException ex2) when (ex2.Message.Contains("overlap") || IsStreamNotFound(ex2))
        {
            throw new InvalidOperationException($"Stream/consumer issue: {ex2.Message}");
        }
    }
    
    
    private StreamConfig CreateStreamConfig(string streamName, string subjectPattern)
    {
        return new StreamConfig
        {
            Name = streamName,
            Subjects = GetStreamSubjects(subjectPattern),
            Storage = StreamConfigStorage.File,
            Retention = StreamConfigRetention.Limits,
            MaxMsgs = 100_000,
            MaxBytes = 100 * 1024 * 1024, // 100 MB
            MaxAge = TimeSpan.FromDays(30),
            MaxMsgSize = 1024 * 1024, // 1 MB
            DuplicateWindow = TimeSpan.FromMinutes(2),
            Discard = StreamConfigDiscard.Old,
            NumReplicas = 1,
            DenyDelete = false,
            DenyPurge = false,
            DiscardNewPerSubject = false,
            MaxConsumers = -1,
            MaxMsgsPerSubject = -1,
            Metadata = new Dictionary<string, string>
            {
                ["created-by"] = _connectionOptions?.ClientId,
                ["created-at"] = DateTime.UtcNow.ToString("O")
            }
        };
    }
    
    private ConsumerConfig CreateConsumerConfig(string durableName, string filterSubject)
    {
        return new ConsumerConfig
        {
            Name = durableName,
            DurableName = durableName,
            FilterSubject = filterSubject,
            DeliverSubject = GetDeliverSubject(durableName),
            DeliverGroup =  $"{durableName}_group",
            
            DeliverPolicy = ConsumerConfigDeliverPolicy.New,
            ReplayPolicy = ConsumerConfigReplayPolicy.Instant,
            
          
            AckPolicy = ConsumerConfigAckPolicy.Explicit,
            AckWait = TimeSpan.FromSeconds(30),
            MaxAckPending = 1000,
            
         
            MaxDeliver = 5,
        
            RateLimitBps = 100,
            SampleFreq = "100%",
            
         
            FlowControl = false,
            IdleHeartbeat = TimeSpan.FromSeconds(30),
            
       
            HeadersOnly = false,
            
         
            MemStorage = false
        };
    }
    
    private string[] GetStreamSubjects(string subjectPattern)
    {
        if (subjectPattern.EndsWith(".*"))
        {
            return new[] { subjectPattern.Replace(".*", ".>") };
        }
        return new[] { subjectPattern };
    }
    
    private string GetDeliverSubject(string durableName)
    {
        return $"deliver.to.{durableName}";
    }
    
    private bool IsConsumerNotFound(Exception ex)
    {
        return IsNotFoundError(ex, "consumer");
    }

    private bool IsStreamNotFound(Exception ex)
    {
        return IsNotFoundError(ex, "stream");
    }
}