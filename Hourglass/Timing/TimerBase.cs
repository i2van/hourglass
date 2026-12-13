// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TimerBase.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.ComponentModel;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Serialization;

namespace Hourglass.Timing;

/// <summary>
/// The state of a timer.
/// </summary>
public enum TimerState
{
    /// <summary>
    /// Indicates that the timer is stopped.
    /// </summary>
    Stopped,

    /// <summary>
    /// Indicates that the timer is running.
    /// </summary>
    Running,

    /// <summary>
    /// Indicates that the timer is paused.
    /// </summary>
    Paused,

    /// <summary>
    /// Indicates that the timer is expired.
    /// </summary>
    Expired
}

/// <summary>
/// A countdown timer.
/// </summary>
public abstract class TimerBase : IDisposable, INotifyPropertyChanged
{
    /// <summary>
    /// The default period of time between timer ticks.
    /// </summary>
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(1);

    /// <summary>
    /// A <see cref="DispatcherTimer"/>.
    /// </summary>
    private readonly DispatcherTimer _dispatcherTimer;

    /// <summary>
    /// The local time the timer state was last computed for.
    /// </summary>
    private DateTime _stateTime;

    /// <summary>
    /// The <see cref="Tick"/> event handlers.
    /// </summary>
    private EventHandler? _tick;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerBase"/> class.
    /// </summary>
    protected TimerBase()
    {
        _dispatcherTimer = new()
        {
            Interval = DefaultInterval
        };
        _dispatcherTimer.Tick += delegate { Update(); };
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerBase"/> class.
    /// </summary>
    /// <param name="timerInfo">A <see cref="TimerInfo"/> representing the state of the <see cref="TimerBase"/>.</param>
    protected TimerBase(TimerInfo timerInfo)
        : this()
    {
        State = timerInfo.State;
        StartTime = timerInfo.StartTime;
        EndTime = timerInfo.EndTime;
        TimeElapsed = timerInfo.TimeElapsed;
        TimeLeft = timerInfo.TimeLeft;
        TimeExpired = timerInfo.TimeExpired;
        TotalTime = timerInfo.TotalTime;

        if (State == TimerState.Running)
        {
            _dispatcherTimer.Start();
        }
    }

    /// <summary>
    /// Raised when the timer is started.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Started;

    /// <summary>
    /// Raised when the timer is restarted.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Restarted;

    /// <summary>
    /// Raised when the timer is paused.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Paused;

    /// <summary>
    /// Raised when the timer is resumed from a paused state.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Resumed;

    /// <summary>
    /// Raised when the time left of a running or paused timer is adjusted.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Adjusted;

    /// <summary>
    /// Raised when the timer is stopped.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Stopped;

    /// <summary>
    /// Raised when the timer expires.
    /// </summary>
    public event EventHandler<TimerEventArgs>? Expired;

    /// <summary>
    /// Raised when the timer ticks.
    /// </summary>
    /// <remarks>
    /// An expired timer ticks only while this event has subscribers, e.g., a bound window, as nothing else observes the
    /// time expired.
    /// </remarks>
    public event EventHandler? Tick
    {
        add
        {
            _tick += value;

            if (State == TimerState.Expired && !Disposed)
            {
                _dispatcherTimer.Start();
            }
        }

        remove
        {
            _tick -= value;
            StopTickingIfExpiredAndUnobserved();
        }
    }

    /// <summary>
    /// Raised when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the <see cref="TimerState"/> of this timer.
    /// </summary>
    public TimerState State { get; private set; } = TimerState.Stopped;

    /// <summary>
    /// Gets or sets value indicating whether this timer should be saved on closing.
    /// </summary>
    public bool ShouldBeSaved { get; set; } = true;

    /// <summary>
    /// Gets the <see cref="DateTime"/> that this timer was started if the <see cref="State"/> is <see
    /// cref="TimerState.Running"/> or <see cref="TimerState.Expired"/>, or <see langword="null"/> otherwise.
    /// </summary>
    public DateTime? StartTime { get; protected set; }

    /// <summary>
    /// Gets the <see cref="DateTime"/> that this timer will expire or has expired if the <see cref="State"/> is
    /// <see cref="TimerState.Running"/> or <see cref="TimerState.Expired"/>, or <see langword="null"/> otherwise.
    /// </summary>
    public DateTime? EndTime { get; protected set; }

    /// <summary>
    /// Gets a <see cref="TimeSpan"/> representing the time elapsed since this timer started if the <see
    /// cref="State"/> is <see cref="TimerState.Running"/>, <see cref="TimerState.Paused"/>, or <see
    /// cref="TimerState.Expired"/>, or <see langword="null"/> otherwise.
    /// </summary>
    public TimeSpan? TimeElapsed { get; private set; }

    /// <summary>
    /// Gets a <see cref="TimeSpan"/> representing the time left until this timer expires if the <see
    /// cref="State"/> is <see cref="TimerState.Running"/> or <see cref="TimerState.Paused"/>, <see
    /// cref="TimeSpan.Zero"/> if the <see cref="State"/> is <see cref="TimerState.Expired"/>, or <see langword="null"/>
    /// otherwise.
    /// </summary>
    public TimeSpan? TimeLeft { get; private set; }

    /// <summary>
    /// Gets a <see cref="TimeSpan"/> representing the time since this timer has expired if the <see cref="State"/>
    /// is <see cref="TimerState.Expired"/>, <see cref="TimeSpan.Zero"/> if the <see cref="State"/> is <see
    /// cref="TimerState.Running"/> or <see cref="TimerState.Paused"/>, or <see langword="null"/> otherwise.
    /// </summary>
    public TimeSpan? TimeExpired { get; private set; }

    /// <summary>
    /// Gets a <see cref="TimeSpan"/> representing the total time that this timer will run for or has run for if
    /// the <see cref="State"/> is <see cref="TimerState.Running"/> or <see cref="TimerState.Expired"/>, or
    /// <see langword="null"/> otherwise.
    /// </summary>
    public TimeSpan? TotalTime { get; protected set; }

    /// <summary>
    /// Gets or sets the period of time between timer ticks.
    /// </summary>
    /// <seealso cref="Tick"/>
    public TimeSpan Interval
    {
        get => _dispatcherTimer.Interval;

        set
        {
            if (_dispatcherTimer.Interval == value)
            {
                return;
            }

            _dispatcherTimer.Interval = value;
            PropertyChanged.Notify(this);
        }
    }

    /// <summary>
    /// Gets a value indicating whether this object has been disposed.
    /// </summary>
    public bool Disposed { get; private set; }

    /// <summary>
    /// Starts the timer.
    /// </summary>
    /// <param name="start">The <see cref="DateTime"/> the timer was started.</param>
    /// <param name="end">The <see cref="DateTime"/> the timer expires.</param>
    /// <param name="restarted">Whether this start is an explicit restart.</param>
    protected void Start(DateTime start, DateTime end, bool restarted = false)
    {
        ThrowIfDisposed();

        // Compute the current elapsed and remaining time before raising Started or Restarted so handlers see final
        // values for a start in the past. Expiry is left to Update so Expired is raised after Started or Restarted.
        DateTime now = _stateTime = DateTime.Now;
        DateTime startTime = MathExtensions.Min(start, end);
        TimeSpan totalTime = end - startTime;
        TimerState previousState = State;

        State = TimerState.Running;
        StartTime = startTime;
        EndTime = end;
        TotalTime = totalTime;
        ComputeTimeElapsedAndLeft(now);
        TimeExpired = TimeSpan.Zero;

        PropertyChanged.Notify(this,
            nameof(State),
            nameof(StartTime),
            nameof(EndTime),
            nameof(TimeElapsed),
            nameof(TimeLeft),
            nameof(TimeExpired),
            nameof(TotalTime));

        if (restarted)
        {
            OnRestarted(new(now, previousState));
        }
        else
        {
            OnStarted(new(now, previousState));
        }

        // Start ticking first, so Update can stop it if the timer expires unobserved.
        _dispatcherTimer.Start();

        Update();
    }

    /// <summary>
    /// Pauses the timer.
    /// </summary>
    /// <remarks>
    /// If the <see cref="State"/> is not <see cref="TimerState.Running"/>, this method does nothing.
    /// </remarks>
    public void Pause()
    {
        ThrowIfDisposed();

        if (State != TimerState.Running)
        {
            return;
        }

        DateTime now = _stateTime = DateTime.Now;
        State = TimerState.Paused;
        ComputeTimeElapsedAndLeft(now);
        TimeExpired = TimeSpan.Zero;
        StartTime = null;
        EndTime = null;

        _dispatcherTimer.Stop();

        PropertyChanged.Notify(this,
            nameof(State),
            nameof(StartTime),
            nameof(EndTime),
            nameof(TimeElapsed),
            nameof(TimeExpired),
            nameof(TimeLeft));
        OnPaused(new(now, TimerState.Running));
    }

    /// <summary>
    /// Resumes the timer if the timer is paused.
    /// </summary>
    /// <remarks>
    /// If the <see cref="State"/> is not <see cref="TimerState.Paused"/>, this method does nothing.
    /// </remarks>
    public void Resume()
    {
        ThrowIfDisposed();

        if (State != TimerState.Paused)
        {
            return;
        }

        DateTime now = _stateTime = DateTime.Now;
        State = TimerState.Running;
        EndTime = now + TimeLeft;
        StartTime = EndTime - TotalTime;

        OnResuming();

        ComputeTimeElapsedAndLeft(now);

        PropertyChanged.Notify(this,
            nameof(State),
            nameof(StartTime),
            nameof(EndTime),
            nameof(TotalTime),
            nameof(TimeElapsed),
            nameof(TimeLeft));
        OnResumed(new(now, TimerState.Paused));

        // Start ticking first, so Update can stop it if the timer expires unobserved.
        _dispatcherTimer.Start();

        Update();
    }

    /// <summary>
    /// Adds a time span to the time left until the timer expires, or subtracts it if negative, while the timer is
    /// running or paused. The expiry is not processed, so call <see cref="RaiseAdjusted"/> once the adjustment is
    /// complete, then <see cref="Update"/> or <see cref="Resume"/>, so <see cref="Adjusted"/> is raised before <see
    /// cref="Expired"/>.
    /// </summary>
    /// <param name="delta">The time span to add to the time left.</param>
    /// <returns><see langword="true"/> if the time left was adjusted, or <see langword="false"/> otherwise.</returns>
    protected bool TryAdjustTime(TimeSpan delta)
    {
        switch (State)
        {
            case TimerState.Running when EndTime is not null:
                DateTime now = DateTime.Now;
                DateTime newEndTime = EndTime.Value + delta;
                if (newEndTime <= now)
                {
                    return false;
                }

                _stateTime = now;
                EndTime = newEndTime;
                TotalTime += delta;
                ComputeTimeElapsedAndLeft(now);

                PropertyChanged.Notify(this,
                    nameof(EndTime),
                    nameof(TotalTime),
                    nameof(TimeElapsed),
                    nameof(TimeLeft));

                return true;

            case TimerState.Paused when TimeLeft is not null:
                TimeSpan newTimeLeft = TimeLeft.Value + delta;
                if (newTimeLeft <= TimeSpan.Zero)
                {
                    return false;
                }

                _stateTime = DateTime.Now;
                TimeLeft = newTimeLeft;
                TotalTime += delta;

                PropertyChanged.Notify(this,
                    nameof(TimeLeft),
                    nameof(TotalTime));

                return true;

            default:
                return false;
        }
    }

    /// <summary>
    /// Stops the timer.
    /// </summary>
    /// <remarks>
    /// If the <see cref="State"/> is <see cref="TimerState.Stopped"/>, this method does nothing.
    /// </remarks>
    public void Stop()
    {
        ThrowIfDisposed();

        if (State == TimerState.Stopped)
        {
            return;
        }

        DateTime now = _stateTime = DateTime.Now;
        TimerState previousState = State;
        State = TimerState.Stopped;
        StartTime = null;
        EndTime = null;
        TimeElapsed = null;
        TimeLeft = null;
        TimeExpired = null;
        TotalTime = null;

        _dispatcherTimer.Stop();

        PropertyChanged.Notify(this,
            nameof(State),
            nameof(StartTime),
            nameof(EndTime),
            nameof(TimeLeft),
            nameof(TimeExpired),
            nameof(TotalTime));
        OnStopped(new(now, previousState));
    }

    /// <summary>
    /// Updates the time of a running timer without processing the expiry, so the timer data is current, e.g., for a
    /// timer loaded from the saved state before its first <see cref="Update"/>.
    /// </summary>
    /// <returns>The local time the timer state is computed for.</returns>
    public DateTime UpdateTime()
    {
        ThrowIfDisposed();

        DateTime now = DateTime.Now;

        if (State != TimerState.Running)
        {
            return now;
        }

        _stateTime = now;
        ComputeTimeElapsedAndLeft(now);

        PropertyChanged.Notify(this,
            nameof(TimeElapsed),
            nameof(TimeLeft));
        OnTick();

        return now;
    }

    /// <summary>
    /// Computes the <see cref="TimeElapsed"/> and <see cref="TimeLeft"/> at the specified time from the <see
    /// cref="StartTime"/>, <see cref="EndTime"/> and <see cref="TotalTime"/>.
    /// </summary>
    /// <param name="now">The local time to compute the time for.</param>
    private void ComputeTimeElapsedAndLeft(DateTime now)
    {
        TimeElapsed = MathExtensions.Min(now - (StartTime ?? now), TotalTime ?? TimeSpan.Zero);
        TimeLeft = MathExtensions.Max((EndTime ?? now) - now, TimeSpan.Zero);
    }

    /// <summary>
    /// Updates the state of the timer.
    /// </summary>
    /// <remarks>
    /// When the timer is running, this method is periodically invoked to update the state of the timer.
    /// </remarks>
    /// <returns>The local time the timer state is last computed for, which is later than the update time if the
    /// timer is restarted on expiry, e.g., looped.</returns>
    public DateTime Update()
    {
        ThrowIfDisposed();

        if (State != TimerState.Running && State != TimerState.Expired)
        {
            return DateTime.Now;
        }

        // Update timer state
        DateTime now = _stateTime = DateTime.Now;
        ComputeTimeElapsedAndLeft(now);
        TimeExpired = MathExtensions.Max(now - (EndTime ?? now), TimeSpan.Zero);

        // Raise an event when the timer expires
        if (TimeLeft <= TimeSpan.Zero && State == TimerState.Running)
        {
            State = TimerState.Expired;

            PropertyChanged.Notify(this, nameof(State));
            OnExpired(new(now, TimerState.Running));
        }

        // Raise other events
        PropertyChanged.Notify(this,
            nameof(TimeElapsed),
            nameof(TimeLeft),
            nameof(TimeExpired));
        OnTick();

        StopTickingIfExpiredAndUnobserved();

        return _stateTime;
    }

    /// <summary>
    /// Stops ticking an expired timer without <see cref="Tick"/> subscribers, e.g., a saved timer not bound to any
    /// window, which is refreshed by <see cref="Update"/> on demand instead.
    /// </summary>
    private void StopTickingIfExpiredAndUnobserved()
    {
        if (State == TimerState.Expired && _tick is null)
        {
            _dispatcherTimer.Stop();
        }
    }

    /// <summary>
    /// Returns the representation of the <see cref="TimerInfo"/> used for XML serialization.
    /// </summary>
    /// <returns>The representation of the <see cref="TimerInfo"/> used for XML serialization.</returns>
    public virtual TimerInfo ToTimerInfo()
    {
        return new()
        {
            State = State,
            StartTime = StartTime,
            EndTime = EndTime,
            TimeElapsed = TimeElapsed,
            TimeLeft = TimeLeft,
            TimeExpired = TimeExpired,
            TotalTime = TotalTime
        };
    }

    /// <summary>
    /// Disposes the timer.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Raises the <see cref="Started"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnStarted(TimerEventArgs e)
    {
        Started?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Restarted"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnRestarted(TimerEventArgs e)
    {
        Restarted?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Paused"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnPaused(TimerEventArgs e)
    {
        Paused?.Invoke(this, e);
    }

    /// <summary>
    /// Adjusts the <see cref="StartTime"/>, <see cref="EndTime"/> and <see cref="TotalTime"/> of a resuming timer before
    /// the <see cref="Resumed"/> event is raised.
    /// </summary>
    protected virtual void OnResuming()
    {
    }

    /// <summary>
    /// Raises the <see cref="Resumed"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnResumed(TimerEventArgs e)
    {
        Resumed?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Adjusted"/> event for the time the timer state was last computed for by <see
    /// cref="TryAdjustTime"/>.
    /// </summary>
    protected void RaiseAdjusted()
    {
        OnAdjusted(new(_stateTime, State));
    }

    /// <summary>
    /// Raises the <see cref="Adjusted"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnAdjusted(TimerEventArgs e)
    {
        Adjusted?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Stopped"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnStopped(TimerEventArgs e)
    {
        Stopped?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Expired"/> event.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnExpired(TimerEventArgs e)
    {
        Expired?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="Tick"/> event.
    /// </summary>
    protected virtual void OnTick()
    {
        _tick?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Disposes the timer.
    /// </summary>
    /// <param name="disposing">A value indicating whether this method was invoked by an explicit call to <see
    /// cref="Dispose"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Disposed)
        {
            return;
        }

        Disposed = true;

        if (disposing)
        {
            _dispatcherTimer.Stop();
        }
    }

    /// <summary>
    /// Throws a <see cref="ObjectDisposedException"/> if the object has been disposed.
    /// </summary>
    /// <exception cref="ObjectDisposedException">If the object has been disposed.</exception>
    protected void ThrowIfDisposed()
    {
        if (Disposed)
        {
            throw new ObjectDisposedException(GetType().FullName);
        }
    }

    protected void OnPropertyChanged(string firstPropertyName, params string[] propertyNames)
    {
        PropertyChanged.Notify(this, firstPropertyName, propertyNames);
    }
}