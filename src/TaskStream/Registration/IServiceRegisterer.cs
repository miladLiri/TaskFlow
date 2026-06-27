using Microsoft.Extensions.DependencyInjection;
using TaskStream.Context;

namespace TaskStream.Registration;

public interface IServiceRegisterer
{
    public void Register(IServiceCollection services, BackgroundTaskQueueContext backgroundTaskQueueContext);
}