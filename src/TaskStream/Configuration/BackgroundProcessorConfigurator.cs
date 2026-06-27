using TaskStream.Context;
using TaskStream.Registration;

namespace TaskStream.Configuration;

public class BackgroundProcessorConfigurator(
    BackgroundTaskContext backgroundTaskContext,
    ServiceRegistrationContext serviceRegistrationContext)
{
    protected BackgroundTaskContext BackgroundTaskContext { get; } = backgroundTaskContext;
    protected ServiceRegistrationContext ServiceRegistrationContext { get; } = serviceRegistrationContext;


    protected BackgroundProcessorConfigurator(BackgroundProcessorConfigurator baseConfigurator) 
        : this(baseConfigurator.BackgroundTaskContext, baseConfigurator.ServiceRegistrationContext)
    { }
}
