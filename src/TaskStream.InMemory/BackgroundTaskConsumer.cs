using MassTransit;
using TaskStream.Context;
using TaskStream.InMemory.BackPressure;

namespace TaskStream.InMemory;

public class BackgroundTaskConsumer<TBackgroundTask> (
    IBackgroundTaskProcessor<TBackgroundTask> processor,
    BackgroundTaskQueueContext backgroundTaskQueueContext,
    InMemoryBackPressureContext backPressureContext)
    : IConsumer<TBackgroundTask>
    where TBackgroundTask : class
{
    public async Task Consume(ConsumeContext<TBackgroundTask> context)
    {
        BackgroundTaskContext taskContext = backgroundTaskQueueContext.GetTaskContext<TBackgroundTask>();
        BackPressureController backPressureController = backPressureContext.GetController(taskContext.Id);
        try
        {
            await processor.ProcessAsync(context.Message);
        }
        catch (Exception ex)
        {
            await processor.FailOverAsync(ex, context.Message);
        }
        finally
        {
            backPressureController.ReleaseAdmission();
            taskContext.OnBackgroundTaskProcessed();
        }
    }
}