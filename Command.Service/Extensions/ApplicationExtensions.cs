using Command.Service.Service;

namespace Command.Service.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ICommandService, CommandService>();
        return services;
    }
}