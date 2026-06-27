namespace TaskStream.BackPressure;

public enum ThrottleBehavior
{
    WAIT,
    DISCARD,
    FAIL_FAST,
}