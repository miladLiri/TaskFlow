using TaskStream.BackPressure;
using TaskStream.Context;

namespace TaskStream.Configuration;

public class BackPressureConfigurator(BackgroundTaskContext backgroundTaskContext)
{
    public BackPressureConfigurator WithConcurrentProcessCapacity(int concurrentProcessCapacity)
    {
        if (concurrentProcessCapacity < 1)
            return this;

        backgroundTaskContext.BackPressureConfig.ConcurrentProcessCapacity = concurrentProcessCapacity;
        return this;
    }

    public BackPressureConfigurator WithThrottleBehavior(ThrottleBehavior throttleBehavior)
    {
        backgroundTaskContext.BackPressureConfig.ThrottleBehavior = throttleBehavior;
        return this;
    }
}