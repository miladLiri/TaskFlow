using MassTransit;
using MassTransit.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaskStream.Context;
using TaskStream.Dispatch;
using TaskStream.InMemory.BackPressure;

namespace TaskStream.InMemory;

public interface IMassTransitBackgroundBus : IBus;

public class InMemoryBackgroundTaskDispatcher(
    InMemoryBackPressureContext backPressureContext,
    Bind<IMassTransitBackgroundBus, ISendEndpointProvider> sendEndpointProvider,
    ILogger<InMemoryBackgroundTaskDispatcher> logger) 
    : IBackgroundTaskDispatcher
{
    public async Task SendAsync<TBackgroundTask>(
        TBackgroundTask backgroundTask, 
        BackgroundTaskContext backgroundTaskContext,
        CancellationToken ct = default) where TBackgroundTask : class
    {
        BackPressureController backPressureController = backPressureContext.GetController(backgroundTaskContext.Id);

        QueueAdmissionResult admissionResult = await backPressureController.TryGetAdmission();

        if (admissionResult.IsDenied)
            return;
        
        try
        {
            Uri endpoint = new($"exchange:{backgroundTaskContext.Id}");
            ISendEndpoint sendEndpoint = await sendEndpointProvider.Value.GetSendEndpoint(endpoint);
            await sendEndpoint.Send(backgroundTask, ct);
            backgroundTaskContext.OnBackgroundTaskQueued();
        }
        catch(Exception ex)
        {
            logger.LogError(ex, "Failed to Enqueue Background Task {Guid}", backgroundTaskContext.Id);
            throw;
        }
    }
}