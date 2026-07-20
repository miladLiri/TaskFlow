namespace TaskStream.WebApiSample.BackgroundTask;



public interface ITask<TInput>
{
    public void Execute(TInput input);
}





public class MyTask : ITask<int>
{
    public void Execute(int input) => Console.WriteLine(input);
}

public class TaskExecuter 
{
    public void Execute<TTask, TInput>(TInput input, CancellationToken ct = default)
        where TTask : class, ITask<TInput>
    {
        TTask task = Activator.CreateInstance<TTask>();
        task.Execute(input);
    }
}


public class TaskExecuterApi<TTask>
{
    public void Execute<TInput>(TInput input, CancellationToken ct = default)
}


public class Test
{
    Test()
    {
        TaskExecuter executer = new TaskExecuter();
        executer.Execute<MyTask,>(2);
    }
}





public record IdleDelayTask
{
    public int DelayTimeInSeconds { get; init; }
}


public class IdleDelayTaskProcessor : IBackgroundTaskProcessor<IdleDelayTask>
{
    public async  ValueTask ProcessAsync(IdleDelayTask backgroundTask, CancellationToken ct = default)
    {
        await Task.Delay(TimeSpan.FromSeconds(backgroundTask.DelayTimeInSeconds), ct);
        Console.WriteLine("Finished");
    }

    public async ValueTask FailOverAsync(Exception ex, IdleDelayTask backgroundTask, CancellationToken ct = default)
    {
        Console.WriteLine("Failure");
    }
}