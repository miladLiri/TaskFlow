using Microsoft.AspNetCore.Http.HttpResults;
using TaskStream;
using TaskStream.BackPressure;
using TaskStream.InMemory.Configuration;
using TaskStream.Registration;
using TaskStream.WebApiSample.BackgroundTask;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddTaskQueue(cfg =>
{
    cfg.AddBackgroundTask<IdleDelayTask>()
        .WithInMemoryProcessor<IdleDelayTaskProcessor>()
        .WithConcurrentProcessCapacity(10)
        .WithThrottleBehavior(ThrottleBehavior.FAIL_FAST);
});



var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/run", (IBackgroundTaskQueue taskQueue) =>
    {
        taskQueue.EnqueueAsync(new IdleDelayTask(){DelayTimeInSeconds = 20});
        Console.WriteLine("sent");
        return "done";
    })
    .WithName("run");

app.Run();

