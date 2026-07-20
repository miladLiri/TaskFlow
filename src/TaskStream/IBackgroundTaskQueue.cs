namespace TaskStream;

public interface IBackgroundTaskQueue
{
    Task EnqueueAsync<TBackgroundTask>(TBackgroundTask backgroundTask, CancellationToken ct = default)
        where TBackgroundTask : class;
    
    Task EnqueueAsync<TBackgroundTask>(dynamic input, CancellationToken ct = default)
        where TBackgroundTask : class, IBackgroundTask;
}