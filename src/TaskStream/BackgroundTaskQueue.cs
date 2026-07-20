using TaskStream.Context;
using TaskStream.Dispatch;

namespace TaskStream;

public class BackgroundTaskQueue(
    BackgroundTaskQueueContext backgroundTaskQueueContext,
    BackgroundTaskDispatcherFactory dispatcherFactory
    ) : IBackgroundTaskQueue
{
    public async Task EnqueueAsync<TBackgroundTask>(TBackgroundTask backgroundTask, CancellationToken ct = default) 
        where TBackgroundTask : class
    {
        BackgroundTaskContext taskContext = backgroundTaskQueueContext.GetTaskContext<TBackgroundTask>();
        IBackgroundTaskDispatcher dispatcher = dispatcherFactory.GetDispatcher(taskContext.DispatcherType);
        await dispatcher.SendAsync(backgroundTask, taskContext, ct);
    }

    public async Task EnqueueAsync<TBackgroundTask>(dynamic input, CancellationToken ct = default) 
        where TBackgroundTask : class, IBackgroundTask
    {
        BackgroundTaskContext taskContext = backgroundTaskQueueContext.GetTaskContext<TBackgroundTask>();
        IBackgroundTaskDispatcher dispatcher = dispatcherFactory.GetDispatcher(taskContext.DispatcherType);
        await dispatcher.SendAsync<TBackgroundTask>(input, taskContext, ct);
    }
}