namespace TaskStream.BackPressure;

public class BackPressureState
{
    public volatile int ProcessingCount = 0;
    public volatile int CompletedCount = 0;

    public new string ToString()
        => $"Processing {ProcessingCount} | Finished {CompletedCount}";
}