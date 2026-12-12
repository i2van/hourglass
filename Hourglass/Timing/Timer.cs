// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Timer.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Parsing;
using Hourglass.Properties;
using Hourglass.Serialization;

namespace Hourglass.Timing;

// ReSharper disable ExceptionNotDocumented

/// <summary>
/// A countdown timer.
/// </summary>
public sealed class Timer : TimerBase
{
    /// <summary>
    /// The explicit start time the timer was started at, or <see langword="null"/> if the timer was started at the current time.
    /// </summary>
    private DateTime? _explicitStart;

    /// <summary>
    /// The total amount the end time has been adjusted by since the timer was started, so a fixed end time can be
    /// corrected on resume.
    /// </summary>
    private TimeSpan _adjustment;

    /// <summary>
    /// The timer input including every adjustment made to it, or <see langword="null"/> if the timer has not been adjusted.
    /// </summary>
    private string? _adjustedInput;

    /// <summary>
    /// The timer that notifies when the displayed <see cref="TriggerTime"/> of a paused timer changes, or <see
    /// langword="null"/> if it has not been needed yet.
    /// </summary>
    private DispatcherTimer? _pausedTriggerTimeTimer;

    /// <summary>
    /// The <see cref="TriggerTimeAsString"/> of a paused timer last notified about.
    /// </summary>
    private string? _pausedTriggerTimeAsString;

    /// <summary>
    /// Initializes a new instance of the <see cref="Timer"/> class.
    /// </summary>
    /// <param name="options">Configuration data for this timer.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/></exception>
    public Timer(TimerOptions? options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        TimerStart = null;
        Options = TimerOptions.FromTimerOptions(options)!;

        UpdateHourglassTimer();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Timer"/> class.
    /// </summary>
    /// <param name="timerInfo">A <see cref="TimerInfo"/> representing the state of the <see
    /// cref="Timer"/>.</param>
    public Timer(TimerInfo timerInfo)
        : base(timerInfo)
    {
        TimerStart = TimerStart.FromTimerStartInfo(timerInfo.TimerStart);
        Iteration = timerInfo.Iteration;
        _adjustment = timerInfo.Adjustment ?? TimeSpan.Zero;
        _adjustedInput = timerInfo.AdjustedInput;
        Options = TimerOptions.FromTimerOptionsInfo(timerInfo.Options) ?? new();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
    }

    /// <summary>
    /// Gets the configuration data for this timer.
    /// </summary>
    public TimerOptions Options { get; }

    /// <summary>
    /// Gets the <see cref="TimerStart"/> used to start this timer, or <see langword="null"/> if the <see
    /// cref="TimerBase.State"/> is <see cref="TimerState.Stopped"/>.
    /// </summary>
    public TimerStart? TimerStart { get; private set; }

    /// <summary>
    /// Gets the timer input to edit, including every adjustment made to it, or <see langword="null"/> if the <see
    /// cref="TimerBase.State"/> is <see cref="TimerState.Stopped"/>.
    /// </summary>
    public string? TimerStartInput => _adjustedInput ?? TimerStart?.OriginalInput;

    /// <summary>
    /// Gets the original timer input, or the trigger time if there is no original input, or <see langword="null"/>
    /// if neither is available.
    /// </summary>
    public string? OriginalInputOrTriggerTime =>
        TimerStart?.HasOriginalInput == true
            ? TimerStart.OriginalInput
            : TriggerTimeAsString;

    /// <summary>
    /// Gets the time the timer expires at, reflecting every adjustment, pause and resume, or <see langword="null"/>
    /// if it is unknown, i.e., the timer is stopped, or paused and its trigger time moves while it is paused.
    /// </summary>
    public DateTime? TriggerTime =>
        State switch
        {
            TimerState.Running or TimerState.Expired => EndTime,
            TimerState.Paused when TryGetFixedEndTime(out DateTime fixedEnd) => fixedEnd,
            _ => null
        };

    /// <summary>
    /// Gets the string representation of the <see cref="TriggerTime"/>, or <see langword="null"/> if it is unknown.
    /// </summary>
    public string? TriggerTimeAsString =>
        TriggerTime is { } triggerTime
            ? FormatTime(triggerTime)
            : null;

    /// <summary>
    /// Gets the iteration of the timer, which starts at 1 and increases each time the timer is restarted or loops.
    /// </summary>
    public uint Iteration { get; private set; } = 1;

    /// <summary>
    /// Gets the percentage of time left until the timer expires.
    /// </summary>
    public double? TimeLeftAsPercentage { get; private set; }

    /// <summary>
    /// Gets the percentage of time elapsed since the timer was started.
    /// </summary>
    public double? TimeElapsedAsPercentage { get; private set; }

    /// <summary>
    /// Gets the string representation of the time left until the timer expires.
    /// </summary>
    public string? TimeLeftAsString { get; private set; }

    /// <summary>
    /// Gets the string representation of the time elapsed since the timer was started.
    /// </summary>
    public string? TimeElapsedAsString { get; private set; }

    /// <summary>
    /// Gets the string representation of the time since the timer expired.
    /// </summary>
    public string? TimeExpiredAsString { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer supports pause.
    /// </summary>
    public bool SupportsPause => !Options.LockInterface && TimerStart is not null;

    /// <summary>
    /// Gets a value indicating whether the timer supports restarting.
    /// </summary>
    public bool SupportsRestart => TimerStart is not null;

    /// <summary>
    /// Returns a <see cref="Timer"/> for a <see cref="TimerInfo"/>.
    /// </summary>
    /// <param name="timerInfo">A <see cref="TimerInfo"/>.</param>
    /// <returns>The <see cref="Timer"/> for the <see cref="TimerInfo"/>.</returns>
    public static Timer? FromTimerInfo(TimerInfo? timerInfo) => timerInfo is null ? null : new(timerInfo);

    /// <summary>
    /// Starts the timer.
    /// </summary>
    /// <param name="newTimerStart">A <see cref="TimerStart"/>.</param>
    /// <param name="startPaused">A value indicating whether to start the timer in a paused state.</param>
    /// <param name="startTime">A date-time <see cref="TimerStart"/> identifying the most recent moment the timer
    /// counts from, or <see langword="null"/> to start the timer now.</param>
    /// <returns>A value indicating whether the timer was started successfully.</returns>
    /// <exception cref="ObjectDisposedException">If the timer has been disposed.</exception>
    public bool Start(TimerStart newTimerStart, bool startPaused = false, TimerStart? startTime = null) =>
        StartWithIteration(newTimerStart, 1, startPaused, startTime);

    /// <summary>
    /// Starts the timer with the specified iteration. The iteration is set before the timer start is published so the UI never shows an intermediate value.
    /// </summary>
    /// <param name="newTimerStart">The timer start.</param>
    /// <param name="iteration">The iteration to start with.</param>
    /// <param name="startPaused">Whether to start the timer paused.</param>
    /// <param name="startTime">The date-time <see cref="TimerStart"/> identifying the moment the timer counts from, or
    /// <see langword="null"/> to start the timer now.</param>
    /// <param name="restarted">Whether this start is an explicit restart.</param>
    /// <returns>A value indicating whether the timer was started successfully.</returns>
    private bool StartWithIteration(TimerStart newTimerStart, uint iteration, bool startPaused, TimerStart? startTime, bool restarted = false)
    {
        ThrowIfDisposed();

        DateTime now = DateTime.Now;
        DateTime start = now;
        if (startTime is not null && !startTime.TryGetStartTime(now, out start))
        {
            return false;
        }

        if (newTimerStart.TryGetEndTime(start, out var end))
        {
            SetIteration(iteration);

            _adjustment = TimeSpan.Zero;
            _adjustedInput = null;
            TimerStart = newTimerStart;
            OnPropertyChanged(nameof(TimerStart));

            _explicitStart = startTime is null ? null : start;
            Start(start, end, restarted);

            if (startPaused && SupportsPause)
            {
                Pause();
            }

            return true;
        }

        return false;
    }

    /// <inheritdoc />
    protected override void OnResuming()
    {
        if (!TryGetFixedEndTime(out DateTime fixedEnd))
        {
            return;
        }

        // Correct EndTime back to the fixed target derived from OriginalInput and adjust TotalTime accordingly.
        EndTime = fixedEnd;
        TotalTime = fixedEnd - (StartTime ?? DateTime.Now);
    }

    /// <summary>
    /// Gets the fixed end time of a date-time timer, including every adjustment made to it.
    /// </summary>
    /// <param name="fixedEnd">The fixed end time, if it is in the future.</param>
    /// <returns><see langword="true"/> if the timer is a date-time timer whose fixed end time is in the future, or
    /// <see langword="false"/> otherwise.</returns>
    private bool TryGetFixedEndTime(out DateTime fixedEnd)
    {
        if (TimerStart?.Type != TimerStartType.DateTime ||
            !TimerStart.TryGetEndTime(_explicitStart ?? DateTime.Now, out fixedEnd))
        {
            fixedEnd = default;
            return false;
        }

        fixedEnd += _adjustment;
        return fixedEnd > DateTime.Now;
    }

    /// <summary>
    /// Remembers the displayed <see cref="TriggerTime"/> and schedules a check for the next time it changes while the
    /// timer is paused, as nothing else updates a paused timer.
    /// </summary>
    private void UpdatePausedTriggerTimeTimer()
    {
        _pausedTriggerTimeAsString = TriggerTimeAsString;
        SchedulePausedTriggerTimeCheck();
    }

    /// <summary>
    /// Schedules a check for when the trigger time of a paused date-time timer passes or its day label changes, at
    /// most <see cref="MaxPausedTriggerTimeCheckInterval"/> ahead so daylight saving time and clock changes are picked
    /// up, as is an unknown trigger time becoming known again, e.g., when a recurring time of day rolls over.
    /// </summary>
    private void SchedulePausedTriggerTimeCheck()
    {
        _pausedTriggerTimeTimer?.Stop();

        if (Disposed || State != TimerState.Paused || TimerStart?.Type != TimerStartType.DateTime)
        {
            return;
        }

        DateTime now = DateTime.Now;
        DateTime next = now + MaxPausedTriggerTimeCheckInterval;
        if (TryGetFixedEndTime(out DateTime fixedEnd))
        {
            next = MathExtensions.Min(MathExtensions.Min(next, now.Date.AddDays(1)), fixedEnd);
            DateTime tomorrow = fixedEnd - OneDay;
            if (tomorrow > now && tomorrow < next)
            {
                next = tomorrow;
            }
        }

        if (_pausedTriggerTimeTimer is null)
        {
            _pausedTriggerTimeTimer = new();
            _pausedTriggerTimeTimer.Tick += delegate { CheckPausedTriggerTime(); };
        }

        // Fire just after the change, so the trigger time is already updated.
        _pausedTriggerTimeTimer.Interval = MathExtensions.Min(
            next - now + TimeSpan.FromMilliseconds(100),
            MaxPausedTriggerTimeCheckInterval);
        _pausedTriggerTimeTimer.Start();
    }

    /// <summary>
    /// Notifies when the displayed <see cref="TriggerTime"/> of a paused timer has changed, and schedules the next check.
    /// </summary>
    private void CheckPausedTriggerTime()
    {
        string? triggerTime = TriggerTimeAsString;
        SchedulePausedTriggerTimeCheck();

        if (triggerTime == _pausedTriggerTimeAsString)
        {
            return;
        }

        _pausedTriggerTimeAsString = triggerTime;
        OnPropertyChanged(nameof(TriggerTime), nameof(TriggerTimeAsString), nameof(OriginalInputOrTriggerTime));
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _pausedTriggerTimeTimer?.Stop();
        }
    }

    /// <summary>
    /// Restarts the timer.
    /// </summary>
    /// <exception cref="ObjectDisposedException">If the timer has been disposed.</exception>
    public void Restart()
    {
        ThrowIfDisposed();

        TimerStart? actualTimerStart = TimerStart;
        if (actualTimerStart is not null)
        {
            StartWithIteration(actualTimerStart, Iteration + 1, false, null, restarted: true);
        }
    }

    /// <summary>
    /// Applies a sequence of time span offsets, in order, to the time left of a running or paused timer. The sequence is
    /// applied as a whole: if the result cannot be applied, the timer is left unchanged. A paused timer is resumed once
    /// adjusted.
    /// </summary>
    /// <param name="offsets">The time span offsets, where a <see cref="NegativeOffset"/> is subtracted rather than added.
    /// </param>
    /// <param name="input">The text of the offsets, which is appended to the <see cref="TimerStartInput"/>.</param>
    /// <returns>A value indicating whether the timer was adjusted successfully.</returns>
    /// <exception cref="ObjectDisposedException">If the timer has been disposed.</exception>
    public bool Adjust(IReadOnlyList<Offset> offsets, string input)
    {
        ThrowIfDisposed();

        if (offsets.Count == 0 || TimerStart is null || State is not (TimerState.Running or TimerState.Paused))
        {
            return false;
        }

        bool paused = State == TimerState.Paused;
        DateTime reference = paused ? DateTime.Now + (TimeLeft ?? TimeSpan.Zero) : (EndTime ?? DateTime.Now);

        DateTime adjustedReference = reference;
        foreach (Offset offset in offsets)
        {
            bool computed = offset switch
            {
                NegativeOffset negativeOffset => negativeOffset.Value.TryGetStartTime(adjustedReference, out adjustedReference),
                _ => offset.Value.TryGetEndTime(adjustedReference, out adjustedReference),
            };
            if (!computed)
            {
                return false;
            }
        }

        TimeSpan delta = adjustedReference - reference;
        if (!TryAdjustTime(delta))
        {
            return false;
        }

        _adjustment += delta;
        _adjustedInput = $"{TimerStartInput} {input.Trim()}";

        RaiseAdjusted();

        if (paused)
        {
            Resume();
        }
        else
        {
            Update();
        }

        return true;
    }

    /// <summary>
    /// Appends the iteration to the specified title when the iteration is shown. Without a title, only the iteration is returned.
    /// </summary>
    /// <param name="title">A title.</param>
    /// <returns>The title with the iteration appended, or the title unchanged when the iteration is not shown.</returns>
    public string? GetTitleWithIteration(string? title) =>
        Options.ShowIteration
            ? string.IsNullOrWhiteSpace(title)
                ? string.Format(CultureInfo.CurrentCulture, Resources.IterationOnlyFormat, Iteration)
                : string.Format(CultureInfo.CurrentCulture, Resources.TitleWithIterationFormat, title, Iteration)
            : title;

    /// <inheritdoc />
    public override string ToString()
    {
        string? titleText = GetTitleWithIteration(Options.Title);

        string resourceName = string.Format(
            CultureInfo.InvariantCulture,
            "Timer{0}{1}{2}FormatString",
            State,
            string.IsNullOrWhiteSpace(titleText) ? string.Empty : Resources.WithTitleText,
            Options.LoopTimer ? Resources.LoopedText : string.Empty);

        return string.Format(
            Resources.ResourceManager.GetEffectiveProvider(),
            Resources.ResourceManager.GetString(resourceName) ?? GetType().ToString(),
            GetTimeLeft(),
            GetStartOrTriggerTime(),
            titleText);

        string GetTimeLeft() =>
            Options.ShowTimeElapsed
                ? TimeElapsed.ToNaturalString(Options.DigitalClockTime)
                : TimeLeft.RoundUp().ToNaturalString(Options.DigitalClockTime);

        object? GetStartOrTriggerTime() =>
            Options.ShowTriggerTime
                ? FormatEndTime(true)
                : _adjustedInput is not null || TimerStart?.HasOffset == true
                    ? GetCalculatedTime()
                    : TimerStart;

        object? GetCalculatedTime()
        {
            if (TimerStart?.Type == TimerStartType.DateTime)
            {
                DateTime? endTime = EndTime ?? (TimerStart.TryGetEndTime(_explicitStart ?? DateTime.Now, out DateTime fixedEnd)
                    ? fixedEnd + _adjustment
                    : null);

                return endTime is null ? TimerStart : FormatTime(endTime.Value);
            }

            return TotalTime is null ? TimerStart : TotalTime.RoundUp().ToNaturalString(Options.DigitalClockTime);
        }
    }

    /// <inheritdoc />
    public override TimerInfo ToTimerInfo()
    {
        TimerInfo timerInfo = base.ToTimerInfo();
        timerInfo.TimerStart = TimerStartInfo.FromTimerStart(TimerStart);
        timerInfo.Iteration = Iteration;
        timerInfo.Adjustment = _adjustment == TimeSpan.Zero ? null : _adjustment;
        timerInfo.AdjustedInput = _adjustedInput;
        timerInfo.Options = TimerOptionsInfo.FromTimerOptions(Options);
        return timerInfo;
    }

    /// <inheritdoc />
    protected override void OnStarted(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
        base.OnStarted(e);
    }

    /// <inheritdoc />
    protected override void OnRestarted(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
        base.OnRestarted(e);
    }

    /// <inheritdoc />
    protected override void OnPaused(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
        base.OnPaused(e);
    }

    /// <inheritdoc />
    protected override void OnResumed(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
        base.OnResumed(e);
    }

    /// <inheritdoc />
    protected override void OnAdjusted(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        base.OnAdjusted(e);
    }

    /// <inheritdoc />
    protected override void OnStopped(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        UpdatePausedTriggerTimeTimer();
        base.OnStopped(e);
    }

    /// <inheritdoc />
    protected override void OnExpired(TimerEventArgs e)
    {
        ResetLastEndTime();

        UpdateHourglassTimer();
        base.OnExpired(e);

        if (Options.LoopTimer && State != TimerState.Stopped)
        {
            Loop();
        }
    }

    /// <inheritdoc />
    protected override void OnTick()
    {
        UpdateHourglassTimer();
        base.OnTick();
    }

    /// <summary>
    /// Restarts the timer with the current <see cref="TimerStart"/>.
    /// </summary>
    private void Loop()
    {
        if (EndTime is null || EndTime > DateTime.Now)
        {
            throw new InvalidOperationException();
        }

        DateTime now = DateTime.Now;
        DateTime start = EndTime.Value;
        DateTime end = start;

        // Try to find the current loop iteration
        int iteration = 0;
        while (TimerStart?.TryGetEndTime(start, out end) == true && end <= now && end > start && iteration++ < 10000)
        {
            // Keep looping
            start = end;
        }

        // Loop if we found the current loop iteration
        if (end > now)
        {
            SetIteration(Iteration + 1);
            _adjustment = TimeSpan.Zero;
            _adjustedInput = null;
            Start(start, end);
            if (Options.PauseBeforeLoopTimer)
            {
                Pause();
            }
        }
    }

    /// <summary>
    /// Resets the iteration of the timer to the first iteration.
    /// </summary>
    public void ResetIteration() => SetIteration(1);

    /// <summary>
    /// Sets the iteration of the timer and raises the property changed event if the value changes.
    /// </summary>
    /// <param name="iteration">The new iteration.</param>
    private void SetIteration(uint iteration)
    {
        if (Iteration == iteration)
        {
            return;
        }

        Iteration = iteration;
        OnPropertyChanged(nameof(Iteration));
    }

    /// <summary>
    /// Updates the <see cref="Timer"/> state.
    /// </summary>
    private void UpdateHourglassTimer()
    {
        TimerStart = State != TimerState.Stopped ? TimerStart : null;
        TimeLeftAsPercentage = GetTimeLeftAsPercentage();
        TimeElapsedAsPercentage = GetTimeElapsedAsPercentage();
        TimeLeftAsString = GetTimeLeftAsString(Options.DigitalClockTime);
        TimeElapsedAsString = GetTimeElapsedAsString(Options.DigitalClockTime);
        TimeExpiredAsString = GetTimeExpiredAsString(false); // Always human-readable.

        OnPropertyChanged(
            nameof(TimerStart),
            nameof(TimeLeftAsPercentage),
            nameof(TimeElapsedAsPercentage),
            nameof(TimeLeftAsString),
            nameof(TimeElapsedAsString),
            nameof(TimeExpiredAsString));
    }

    /// <summary>
    /// Returns the percentage of time left until the timer expires.
    /// </summary>
    /// <returns>The percentage of time left until the timer expires.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double? GetTimeLeftAsPercentage()
    {
        if (State == TimerState.Stopped ||
            TimeElapsed is null ||
            TotalTime is null)
        {
            return null;
        }

        if (State == TimerState.Expired)
        {
            return 100.0;
        }

        long timeElapsed = TimeElapsed.Value.Ticks;
        long totalTime = TotalTime.Value.Ticks;

        if (totalTime == 0)
        {
            return 0.0;
        }

        return 100.0 * timeElapsed / totalTime;
    }

    /// <summary>
    /// Returns the percentage of time elapsed since the timer was started.
    /// </summary>
    /// <returns>The percentage of time elapsed since the timer was started.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double? GetTimeElapsedAsPercentage()
    {
        if (State == TimerState.Stopped ||
            TimeLeft is null ||
            TotalTime is null)
        {
            return null;
        }

        if (State == TimerState.Expired)
        {
            return 0.0;
        }

        long timeLeft = TimeLeft.Value.Ticks;
        long totalTime = TotalTime.Value.Ticks;

        if (totalTime == 0)
        {
            return 100.0;
        }

        return 100.0 * timeLeft / totalTime;
    }

    /// <summary>
    /// Returns the string representation of the time left until the timer expires.
    /// </summary>
    /// <param name="compact">Use compact time format.</param>
    /// <returns>The string representation of the time left until the timer expires.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetTimeLeftAsString(bool compact) =>
        State switch
        {
            TimerState.Stopped => Resources.TimerTimerStopped,
            TimerState.Expired => Resources.TimerTimerExpired,
            _ => TimeLeft.RoundUp().ToNaturalString(compact)
        };

    /// <summary>
    /// Returns the string representation of the time elapsed since the timer was started.
    /// </summary>
    /// <param name="compact">Use compact time format.</param>
    /// <returns>The string representation of the time elapsed since the timer was started.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string? GetTimeElapsedAsString(bool compact) =>
        State switch
        {
            TimerState.Stopped => Resources.TimerTimerStopped,
            TimerState.Expired => Resources.TimerTimerExpired,
            _ => TimeElapsed.ToNaturalString(compact)
        };

    /// <summary>
    /// Returns the string representation of the time since the timer expired.
    /// </summary>
    /// <param name="compact">Use compact time format.</param>
    /// <returns>The string representation of the time since the timer expired.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetTimeExpiredAsString(bool compact) =>
        State != TimerState.Expired
            ? FormatEndTime(compact)
            : string.Format(
                Resources.ResourceManager.GetEffectiveProvider(),
                Resources.TimerTimeExpiredFormatString,
                TimeExpired.ToNaturalString(compact));

    private static readonly TimeSpan OneDay = TimeSpan.FromDays(1);

    /// <summary>
    /// The longest time between checks of the trigger time of a paused timer.
    /// </summary>
    private static readonly TimeSpan MaxPausedTriggerTimeCheckInterval = TimeSpan.FromMinutes(1);

    private EndTimeFormatState _endTimeFormatState;
    private DateTime? _endTimeCached;
    private string _endTimeFormatted = string.Empty;

    private void ResetLastEndTime()
    {
        _endTimeFormatState = EndTimeFormatState.Undefined;
        _endTimeCached = null;
        _endTimeFormatted = string.Empty;
    }

    private enum EndTimeFormatState
    {
        Undefined,
        Today,
        Tomorrow,
        Other
    }

    private string FormatEndTime(bool compact = false)
    {
        if (!Options.ShowTriggerTime || EndTime is null)
        {
            return compact ? Resources.TimerUnknownTriggerTime : string.Empty;
        }

        return FormatTime(EndTime.Value);
    }

    /// <summary>
    /// Returns the string representation of a time relative to now: the time only if today or within a day, or the
    /// date and time otherwise.
    /// </summary>
    /// <param name="endTime">A time.</param>
    /// <returns>The string representation of the time.</returns>
    private string FormatTime(DateTime endTime)
    {
        DateTime now = DateTime.Now;

        var endTimeFormatState = true switch
        {
            _ when now.Date == endTime.Date =>
                EndTimeFormatState.Today,
            _ when endTime > now && endTime - now < OneDay =>
                EndTimeFormatState.Tomorrow,
            _ =>
                EndTimeFormatState.Other
        };

        if (_endTimeFormatState == endTimeFormatState && _endTimeCached == endTime)
        {
            return _endTimeFormatted;
        }

        _endTimeFormatState = endTimeFormatState;
        _endTimeCached = endTime;

        return _endTimeFormatted = endTimeFormatState switch
        {
            EndTimeFormatState.Today =>
                endTime.ToLongTimeString(),
            EndTimeFormatState.Tomorrow =>
                string.Format(Resources.TimerTimeTomorrowFormatString, endTime.ToLongTimeString()),
            _ =>
                string.Format(Resources.TimerTimeDateTimeFormatString, endTime.ToLongDateString(), endTime.ToLongTimeString()),
        };
    }
}