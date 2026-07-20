namespace TaskStream;

public class BackgroundTaskEnqueueContext<TBackgroundTask>
    where TBackgroundTask : IBackgroundTask
{
    public async Task EnqueueAsync(CancellationToken ct = default)
    {
        
    }

    public async Task EnqueueAsync<TInput>(TInput input, CancellationToken ct = default)
        where TBackgroundTask : IBackgroundTask<TInput>
    {
        
    }
}