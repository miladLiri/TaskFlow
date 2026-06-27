namespace TaskStream.BackPressure;

public class BackPressureConfig
{
    public int ConcurrentProcessCapacity { get; set; } = int.MaxValue;
    public ThrottleBehavior ThrottleBehavior { get; set; } = ThrottleBehavior.WAIT;

    public bool HasUnlimitedCapacity()
        => ConcurrentProcessCapacity == int.MaxValue;

    public bool HasLimitedCapacity()
        => !HasUnlimitedCapacity();

    public new string ToString()
        => $"Concurrent Process Capacity : {ConcurrentProcessCapacity} | Throttle Behavior : {ThrottleBehavior}";
}