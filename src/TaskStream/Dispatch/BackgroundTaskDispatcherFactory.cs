using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TaskStream.Dispatch;

public class BackgroundTaskDispatcherFactory(
    IServiceProvider serviceProvider, 
    ILogger<BackgroundTaskDispatcherFactory> logger)
{
    public IBackgroundTaskDispatcher GetDispatcher(Type dispatcherType)
    {
        try
        {
            return (IBackgroundTaskDispatcher)serviceProvider.GetRequiredService(dispatcherType);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Invalid Dispatcher Type {dispatcherType}", dispatcherType.Name);
            throw;
        }
    }
}