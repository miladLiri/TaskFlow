namespace TaskStream.Context;

public class BackgroundTaskQueueContext
{
    private readonly Dictionary<Guid, BackgroundTaskContext> _idToContextMap = [];

    public void AddRequestContext(BackgroundTaskContext backgroundTaskContext)
        => _idToContextMap[backgroundTaskContext.Id] = backgroundTaskContext;
    

    public BackgroundTaskContext GetTaskContext<TBackgroundTask>()
        where TBackgroundTask : class
        => _idToContextMap.Values
            .FirstOrDefault(m => m.BackgroundTaskType.Name == typeof(TBackgroundTask).Name) ?? BackgroundTaskContext.Default;

    public List<BackgroundTaskContext> GetTaskContextList()
        => [.. _idToContextMap.Values];
}