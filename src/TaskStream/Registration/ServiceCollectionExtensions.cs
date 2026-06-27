using Microsoft.Extensions.DependencyInjection;
using TaskStream.Configuration;
using TaskStream.Context;
using TaskStream.Dispatch;

namespace TaskStream.Registration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTaskQueue(
        this IServiceCollection services,
        Action<BackgroundTaskConfigurator> configure)
    {
        services.AddScoped<IBackgroundTaskQueue, BackgroundTaskQueue>();
        services.AddScoped<BackgroundTaskDispatcherFactory>();
        
        //update configurator and context
        BackgroundTaskQueueContext backgroundTaskQueueContext = new();
        ServiceRegistrationContext serviceRegistrationContext = new();
        BackgroundTaskConfigurator backgroundServiceConfigurator = new(backgroundTaskQueueContext, serviceRegistrationContext);
        
        configure(backgroundServiceConfigurator);
        services.AddSingleton(backgroundTaskQueueContext);
        
        serviceRegistrationContext.AddServices(services,  backgroundTaskQueueContext);
        return services;
    }
}