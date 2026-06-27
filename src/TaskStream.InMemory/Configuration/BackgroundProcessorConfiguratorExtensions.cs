using TaskStream.Configuration;

namespace TaskStream.InMemory.Configuration;

public static class BackgroundProcessorConfiguratorExtensions
{
    public static BackPressureConfigurator WithInMemoryProcessor<TBackgroundTaskProcessor>(this BackgroundProcessorConfigurator baseConfigurator)
        where TBackgroundTaskProcessor : class, IBackgroundTaskProcessor
        => InMemoryBackgroundProcessorConfigurator.FromBaseConfigurator(baseConfigurator).Configure<TBackgroundTaskProcessor>();
}