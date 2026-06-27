using TaskStream.Context;

namespace TaskStream.InMemory.BackPressure;

public class InMemoryBackPressureContext
{
    private Dictionary<Guid, BackPressureController> _backpressureControllerMap = [];

    public void AddController(BackgroundTaskContext taskContext)
        => _backpressureControllerMap[taskContext.Id] = new BackPressureController(taskContext.BackPressureConfig);

    public BackPressureController GetController(Guid taskId)
        => _backpressureControllerMap.TryGetValue(taskId, out BackPressureController controller)
            ? controller
            : throw new Exception($"InMemory Backpressure Controller for {taskId} not found");

}