using MassTransit;
using TaskStream.Context;
using TaskStream.InMemory.BackPressure;

namespace TaskStream.InMemory;

public class BackgroundTaskConsumer<TBackgroundTask, TInput> (
    TBackgroundTask backgroundTask,
    BackgroundTaskQueueContext backgroundTaskQueueContext,
    InMemoryBackPressureContext backPressureContext)
    : IConsumer<BackgroundTaskEnvoy<TBackgroundTask, TInput>>
    where TBackgroundTask : class, IBackgroundTask<TInput>
{
    public async Task Consume(ConsumeContext<BackgroundTaskEnvoy<TBackgroundTask, TInput>> context)
    {
        BackgroundTaskContext taskContext = backgroundTaskQueueContext.GetTaskContext<TBackgroundTask>();
        BackPressureController backPressureController = backPressureContext.GetController(taskContext.Id);
        try
        {
            await backgroundTask.ExecuteAsync(context.Message.Input);
        }
        catch (Exception ex)
        {
            await backgroundTask.FailOverAsync(ex, context.Message.Input);
        }
        finally
        {
            backPressureController.ReleaseAdmission();
            taskContext.OnBackgroundTaskProcessed();
        }
    }
}