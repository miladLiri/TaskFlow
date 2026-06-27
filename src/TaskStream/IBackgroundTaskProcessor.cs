namespace TaskStream;

public interface IBackgroundTaskProcessor; 

public interface IBackgroundTaskProcessor<in TBackgroundTask> 
    : IBackgroundTaskProcessor
    where TBackgroundTask : class
{
    ValueTask ProcessAsync(TBackgroundTask backgroundTask, CancellationToken ct = default);
    
    ValueTask FailOverAsync(Exception ex, TBackgroundTask backgroundTask, CancellationToken ct = default);
}