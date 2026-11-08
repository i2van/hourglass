using System;

namespace Hourglass.Timing;

/// <summary>
/// Provides data for the timer events.
/// </summary>
/// <param name="eventTime">The local time of the timer event, which the timer state is computed for.</param>
/// <param name="previousState">The timer state before the timer event.</param>
public sealed class TimerEventArgs(DateTime eventTime, TimerState previousState) : EventArgs
{
    /// <summary>
    /// Gets the local time of the timer event, which the timer state is computed for.
    /// </summary>
    public DateTime EventTime { get; } = eventTime;

    /// <summary>
    /// Gets the timer state before the timer event.
    /// </summary>
    public TimerState PreviousState { get; } = previousState;
}
