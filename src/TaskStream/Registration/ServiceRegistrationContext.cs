using Microsoft.Extensions.DependencyInjection;
using TaskStream.Context;

namespace TaskStream.Registration;

public class ServiceRegistrationContext
{
    private readonly List<IServiceRegisterer> _registererList = [];
    
    public void TryAddRegisterer(IServiceRegisterer registerer)
    {
        if(_registererList.Contains(registerer) is false)
            _registererList.Add(registerer);
    }
    
    internal void AddServices(IServiceCollection services, BackgroundTaskQueueContext backgroundTaskQueueContext)
    {
        foreach(var registerer in _registererList)
            registerer.Register(services, backgroundTaskQueueContext);
    }
}