using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using Nats.Messages.Messages;
using Nats.Messages.Processors;
using Nats.Messages.Router;
using Nats.Messages.Section;
using Nats.Messages.Serialize;
using Nats.Messages.Settings;
using INatsClient = Nats.Messages.Client.INatsClient;
using NatsClient = Nats.Messages.Client.NatsClient;

namespace Nats.Messages.Extensions;

public static class NatsExtensions
{
    
    private static readonly Dictionary<(Type Request, Type Response),
            Action<NatsRequestRouter<BalykinMessageBase>>> 
        RegisterProcessorCache = new();
    
    /// <summary>
    /// Добавление клиента Nats.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/>.</param>
    /// <param name="configuration"><see cref="IConfiguration"/>.</param>
    /// <returns></returns>
    public static IServiceCollection AddNatsClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<NatsConnectionOptions>()
            .Bind(configuration.GetSection(Sections.NatsConnection));
        
        services.AddOptions<NatsJetStreamOptions>()
            .Bind(configuration.GetSection(Sections.NatsJetStream));

        // Базовое подключение к NATS.
        services.AddSingleton<NatsConnection>(provider =>
        {
            var options = provider
                .GetRequiredService<IOptions<NatsConnectionOptions>>()
                .Value;

            var natsOptions = NatsOpts.Default with
            {
                Url = options.Broker,
                Name = options.ClientId ?? "NatsClient",
                ConnectTimeout = TimeSpan.FromSeconds(20),
                ReconnectWaitMax = TimeSpan.FromSeconds(5),
                ReconnectWaitMin = TimeSpan.FromSeconds(3),
                Echo = false,
                Verbose = false
            };

            return new NatsConnection(natsOptions);
        });

        // Интерфейсное подключение.
        services.AddSingleton<INatsConnection>(sp =>
            sp.GetRequiredService<NatsConnection>());

        // JetStream‑контекст на том же подключении.
        services.AddSingleton<NatsJSContext>(provider =>
        {
            var connection = provider.GetRequiredService<NatsConnection>();
            return new NatsJSContext(connection);
        });

        
        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<NatsConnectionOptions>>().Value);
        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<NatsJetStreamOptions>>().Value);

        services.AddSingleton<INatsClient, NatsClient>();
        services.AddSingleton(typeof(INatsSerializer<>), typeof(ProtobufNetNatsSerializer<>));
        return services;
    }

    /// <summary>
    /// Добавить обработчики процессоров в Nats.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/>.</param>
    /// <param name="router"><see cref="NatsRequestRouter{TBaseMessage}"/>.</param>
    /// <param name="assemblies">Массив сборок.</param>
    /// <returns></returns>
    public static IServiceCollection AddNatsRequestProcessors(
        this IServiceCollection services,
        NatsRequestRouter<BalykinMessageBase> router,
        params Assembly[] assemblies
    )
    {
     var processorTypes = FindProcessorTypes(assemblies);

         foreach (var processor in processorTypes)
         {
             RegisterProcessorType(services, router, processor);
         }
         return services;
    }

    private static void RegisterProcessorType(
        IServiceCollection services,
        NatsRequestRouter<BalykinMessageBase> router,
        Type processorType)
    {
        var processorInterfaces = processorType.GetInterfaces().Where(IsProcessorInterface);
        foreach (var processorInterface in processorInterfaces)
        {
            RegisterSingleProcessor(
                services,
                router,
                processorType,
                processorInterface);
        }
    }

    private static void RegisterSingleProcessor(
        IServiceCollection services,
        NatsRequestRouter<BalykinMessageBase> router,
        Type implementationType,
        Type processorInterface)
    {
        var genericArgs = processorInterface.GetGenericArguments();
        var requestType = genericArgs[0];
        var responseType = genericArgs[1];
        
        ValidateRequestType(requestType, implementationType);
        
        services.AddScoped(processorInterface, implementationType);
        RegisterInRouter(router, requestType, responseType);
    }
    
    private static void RegisterInRouter(
        NatsRequestRouter<BalykinMessageBase> router,
        Type requestType,
        Type responseType)
    {
        var key = (requestType, responseType);
        if (!RegisterProcessorCache.TryGetValue(key, out var action))
        {
            action = BuildRegisterProcessorAction(requestType, responseType);
            RegisterProcessorCache.Add(key, action);
        }
        
        action(router);
    }
    private static IEnumerable<Type> FindProcessorTypes(
        IEnumerable<Assembly> assemblies)
    {
        foreach (var assembly in assemblies)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (IsConcreteProcessor(type))
                {
                    yield return type;
                }
            }
        }
    }
    
    private static bool IsConcreteProcessor(Type type)
    {
        return type is { IsAbstract: false, IsInterface: false }
               && type.GetInterfaces().Any(IsProcessorInterface);
    }
    
    private static bool IsProcessorInterface(Type @interface)
    {
        return @interface.IsGenericType
               && @interface.GetGenericTypeDefinition() == typeof(INatsRequestProcessor<,>);
    }
    
    private static void ValidateRequestType(
        Type requestType,
        Type processorType)
    {
        if (!typeof(BalykinMessageBase).IsAssignableFrom(requestType))
        {
            throw new InvalidOperationException(
                $"Request type '{requestType.Name}' in processor '{processorType.Name}' " +
                $"must inherit from {nameof(BalykinMessageBase)}.");
        }
    }

    private static Action<NatsRequestRouter<BalykinMessageBase>> BuildRegisterProcessorAction(
        Type requestType,
        Type responseType)
    {
        var routerType = typeof(NatsRequestRouter<BalykinMessageBase>);
        var method = routerType
            .GetMethod(nameof(NatsRequestRouter<BalykinMessageBase>.RegisterProcessor))!
            .MakeGenericMethod(requestType, responseType);
        var routerParam = Expression.Parameter(routerType, "router");
        var call = Expression.Call(routerParam, method);
        var lamda = Expression.Lambda<Action<NatsRequestRouter<BalykinMessageBase>>>(
            call, routerParam);
        return lamda.Compile();
    }
}
