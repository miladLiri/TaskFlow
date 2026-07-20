namespace TaskStream.InMemory;

public record BackgroundTaskEnvoy<TBackgroundTask, TInput>(TInput Input)
    where TBackgroundTask : IBackgroundTask<TInput>;
