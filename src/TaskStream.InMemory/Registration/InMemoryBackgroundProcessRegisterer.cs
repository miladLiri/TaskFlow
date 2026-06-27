using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using TaskStream.Context;
using TaskStream.InMemory.BackPressure;
using TaskStream.Registration;

namespace TaskStream.InMemory.Registration;

public class InMemoryBackgroundProcessRegisterer : IServiceRegisterer
{
    public void Register(IServiceCollection services, BackgroundTaskQueueContext backgroundTaskQueueContext)
    {
        List<BackgroundTaskContext> inMemoryTaskContextList = backgroundTaskQueueContext
            .GetTaskContextList()
            .Where(c => c.DispatcherType == typeof(InMemoryBackgroundTaskDispatcher))
            .ToList();

        InMemoryBackPressureContext backPressureContext = new();
        foreach (var taskContext in inMemoryTaskContextList)
        {
            backPressureContext.AddController(taskContext);
            services.AddScoped(
                typeof(IBackgroundTaskProcessor<>).MakeGenericType(taskContext.BackgroundTaskType),
                taskContext.ProcessorType);
        }
            
        services.AddSingleton(backPressureContext);
        services.AddMassTransit<IMassTransitBackgroundBus>(busRegistrationConfigurator =>
        {
            foreach (var taskContext in inMemoryTaskContextList)
                busRegistrationConfigurator.AddConsumer(
                    typeof(BackgroundTaskConsumer<>).MakeGenericType(taskContext.BackgroundTaskType));

            busRegistrationConfigurator.UsingInMemory((busRegistrationContext, cfg) =>
            {
                cfg.UseNewtonsoftJsonSerializer();
                cfg.UseNewtonsoftJsonDeserializer();
                cfg.UseMessageRetry(r => r.None());
                cfg.UseDelayedRedelivery(r => r.None());
                cfg.UseScheduledRedelivery(r => r.None());
                cfg.ConfigureEndpoints(busRegistrationContext);
            });
        });
    }
}