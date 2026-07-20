using TaskStream.Context;
using TaskStream.Registration;

namespace TaskStream.Configuration;

public class BackgroundTaskConfigurator(
    BackgroundTaskQueueContext backgroundTaskQueueContext, 
    ServiceRegistrationContext serviceRegistrationContext)
{
    public BackgroundProcessorConfigurator AddBackgroundTask<TBackgroundTask>()
        where TBackgroundTask : class, IBackgroundTask
    {
        BackgroundTaskContext backgroundTaskContext = new()
        {
            BackgroundTaskType = typeof(TBackgroundTask),
            
        };
        backgroundTaskQueueContext.AddRequestContext(backgroundTaskContext);
        return new BackgroundProcessorConfigurator(backgroundTaskContext, serviceRegistrationContext);
    }
}