using TaskStream.Configuration;
using TaskStream.InMemory.Registration;

namespace TaskStream.InMemory.Configuration;

public sealed class InMemoryBackgroundProcessorConfigurator : BackgroundProcessorConfigurator
{
    private InMemoryBackgroundProcessorConfigurator(BackgroundProcessorConfigurator baseConfigurator) 
        : base(baseConfigurator)
    {}
    
    public static InMemoryBackgroundProcessorConfigurator FromBaseConfigurator(BackgroundProcessorConfigurator baseConfigurator)
        => new(baseConfigurator);
    
    public BackPressureConfigurator Configure<TBackgroundTaskProcessor>()
        where TBackgroundTaskProcessor : class, IBackgroundTaskProcessor
    {
        BackgroundTaskContext.ProcessorType = typeof(TBackgroundTaskProcessor);
        BackgroundTaskContext.DispatcherType = typeof(InMemoryBackgroundTaskDispatcher);
        
        ServiceRegistrationContext.TryAddRegisterer(new InMemoryBackgroundProcessRegisterer());
        
        return new BackPressureConfigurator(BackgroundTaskContext);
    }
}