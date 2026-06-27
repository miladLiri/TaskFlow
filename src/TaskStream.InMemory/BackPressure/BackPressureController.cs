using TaskStream.BackPressure;
using TaskStream.Context;

namespace TaskStream.InMemory.BackPressure;

public class BackPressureController
{
    private readonly ThrottleBehavior _throttleBehavior;
    private readonly bool _backPressureControlDisabled;
    private readonly SemaphoreSlim _concurrentCapacitySemaphore;
    
    public BackPressureController(BackPressureConfig backPressureConfig)
    {
        _throttleBehavior = backPressureConfig.ThrottleBehavior;
        if (backPressureConfig.HasUnlimitedCapacity())
        {
            _backPressureControlDisabled = true;
            return;
        }
        
        _backPressureControlDisabled = false;
        _concurrentCapacitySemaphore = new SemaphoreSlim(
            backPressureConfig.ConcurrentProcessCapacity, 
             backPressureConfig.ConcurrentProcessCapacity);
    }
    
    public async Task<QueueAdmissionResult> TryGetAdmission()
    {
        if(_backPressureControlDisabled)
            return QueueAdmissionResult.Grant();
        
        switch (_throttleBehavior)
        {
            case ThrottleBehavior.WAIT:
                await _concurrentCapacitySemaphore.WaitAsync(CancellationToken.None);
                return QueueAdmissionResult.Grant();

            case ThrottleBehavior.DISCARD:
                return await _concurrentCapacitySemaphore.WaitAsync(0, CancellationToken.None)
                    ? QueueAdmissionResult.Grant()
                    : QueueAdmissionResult.Deny();

            case ThrottleBehavior.FAIL_FAST:
                return await _concurrentCapacitySemaphore.WaitAsync(0, CancellationToken.None)
                    ? QueueAdmissionResult.Grant()
                    : throw new Exception("Too Many Background Task");

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(BackPressureConfig.ThrottleBehavior),
                    _throttleBehavior.ToString(),
                    "Unknown throttle behavior");
        }
    }

    public void ReleaseAdmission()
    {
        if (_backPressureControlDisabled is false && _concurrentCapacitySemaphore is not null)
            _concurrentCapacitySemaphore?.Release();
    }
}