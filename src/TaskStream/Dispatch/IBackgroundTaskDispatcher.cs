using TaskStream.Context;

namespace TaskStream.Dispatch;

public interface IBackgroundTaskDispatcher
{
    Task SendAsync<TBackgroundTask>(TBackgroundTask backgroundTask, BackgroundTaskContext backgroundTaskContext, CancellationToken ct = default)
        where TBackgroundTask : class;

    Task SendAsync<TBackgroundTask>(dynamic input, BackgroundTaskContext backgroundTaskContext, CancellationToken ct = default)
        where TBackgroundTask : class, IBackgroundTask;
}