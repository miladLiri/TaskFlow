namespace TaskStream;


public interface IBackgroundTask
{
    public static Type InputType;
}


public interface IBackgroundTask<in TInput> : IBackgroundTask 
{
    public new static Type InputType => typeof(TInput);
    
    ValueTask ExecuteAsync(TInput input, CancellationToken ct = default);
    
    ValueTask FailOverAsync(Exception ex, TInput input, CancellationToken ct = default);
}