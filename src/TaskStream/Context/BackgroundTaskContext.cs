using TaskStream.BackPressure;

namespace TaskStream.Context;

public class BackgroundTaskContext
{
    public Guid Id { get; } = Guid.NewGuid();
    
    public Type BackgroundTaskType { get; init; }
    public Type ProcessorType { get; set; } 
    public Type DispatcherType { get; set; }
    
    public BackPressureConfig BackPressureConfig { get; } = new();
    public BackPressureState ServiceState { get; } = new();
    
    public void OnBackgroundTaskQueued()
        => Interlocked.Increment(ref ServiceState.ProcessingCount);
    
    public void OnBackgroundTaskProcessed()
    {
        Interlocked.Decrement(ref ServiceState.ProcessingCount);
        Interlocked.Increment(ref ServiceState.CompletedCount);
    }
    
    public static BackgroundTaskContext Default
        => new();
}


public record QueueAdmissionResult
{
    private QueueAdmissionResult(bool granted)
        => IsDenied = granted;

    public static QueueAdmissionResult Grant()
        => new(true);

    public static QueueAdmissionResult Deny()
        => new(false);

    public bool IsDenied => !field;
}



