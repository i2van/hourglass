// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TimerManager.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

using Hourglass.Properties;
using Hourglass.Timing;
using Hourglass.Windows;

namespace Hourglass.Managers;

/// <summary>
/// Manages timers.
/// </summary>
public sealed class TimerManager : Manager
{
    /// <summary>
    /// The maximum number of timers to persist in settings.
    /// </summary>
    private const int MaxSavedTimers = 30;

    /// <summary>
    /// Singleton instance of the <see cref="TimerManager"/> class.
    /// </summary>
    public static readonly TimerManager Instance = new();

    /// <summary>
    /// The currently loaded timers in reverse chronological order.
    /// </summary>
    private readonly List<Timer> _timers = [];

    /// <summary>
    /// A value indicating whether the saved timers are loaded.
    /// </summary>
    private bool _savedTimersLoaded;

    /// <summary>
    /// The timers in the settings file, i.e., loaded or last saved, which are resumed on startup.
    /// </summary>
    private Timer[] _savedTimers = [];

    /// <summary>
    /// The timers to save, which are in the settings file once the settings are saved, or <see langword="null"/> if
    /// there are none.
    /// </summary>
    private Timer[]? _timersToSave;

    /// <summary>
    /// A value indicating whether the saved running timers are reported paused on exit.
    /// </summary>
    private bool _savedTimersReportedPaused;

    /// <summary>
    /// Prevents a default instance of the <see cref="TimerManager"/> class from being created.
    /// </summary>
    private TimerManager()
    {
        SettingsManager.Instance.Saved += SettingsSaved;
    }

    /// <summary>
    /// Gets the silent mode when all the timers notifications are postponed.
    /// </summary>
    public bool SilentMode
    {
        get => field && Settings.Default.ShowInNotificationArea;
        private set;
    }

    /// <summary>
    /// Gets a list of the currently loaded timers.
    /// </summary>
    public IList<Timer> Timers => _timers.AsReadOnly();

    /// <summary>
    /// Gets a list of the currently loaded timers that are not bound to any <see cref="TimerWindow"/> and are not
    /// <see cref="TimerState.Stopped"/>.
    /// </summary>
    public IReadOnlyCollection<Timer> ResumableTimers => _timers.Where(static t => t is { ShouldBeSaved: true, State: not TimerState.Stopped } && !IsBoundToWindow(t)).ToArray();

    /// <summary>
    /// Gets a list of the currently loaded timers that are bound to any <see cref="TimerWindow"/> and are <see
    /// cref="TimerState.Running"/>.
    /// </summary>
    public IReadOnlyCollection<Timer> RunningTimers => _timers.Where(static t => t.State == TimerState.Running && IsBoundToWindow(t)).ToArray();

    /// <summary>
    /// Loads the saved timers once, which resume running, and runs the app on the <see cref="TimerBase.Resumed"/>
    /// event of the running ones. Call on startup once the command-line arguments are validated, so the saved timers
    /// neither run the app nor expire, e.g., while the usage is shown.
    /// </summary>
    public void LoadSavedTimers()
    {
        if (_savedTimersLoaded)
        {
            return;
        }

        // Keep the saved timers that cannot be read, e.g., saved by a newer version, instead of overwriting them on
        // persist, although the timers added meanwhile are not saved.
        if (Settings.Default.AreTimersUnreadable)
        {
            return;
        }

        // The saved timers are older than any timer added meanwhile.
        int count = _timers.Count;
        _timers.AddRange(Settings.Default.Timers);

        // Set once loaded, so the saved timers are kept if loading fails.
        _savedTimersLoaded = true;
        _savedTimers = [.._timers.Skip(count)];

        foreach (Timer timer in _savedTimers)
        {
            // Saved timers keep running while not bound to any window, so the app is bound to every timer.
            TimerEventAppManager.Bind(timer);

            // Runs before the first update, so Resumed precedes Expired of a timer expired while the app was not
            // running, and the timer data is current at the event time.
            if (timer.State == TimerState.Running)
            {
                TimerEventAppManager.Run(nameof(TimerBase.Resumed), timer.UpdateTime(), timer);
            }
        }
    }

    /// <inheritdoc />
    public override void Persist()
    {
        // Keep the saved timers if they are not loaded.
        if (!_savedTimersLoaded)
        {
            return;
        }

        _timersToSave =
        [
            .._timers
                .Where(static t => t is { ShouldBeSaved: true, State: not TimerState.Stopped and not TimerState.Expired })
                .Where(static t => !t.Options.LockInterface)
                .Take(MaxSavedTimers)
        ];

        Settings.Default.Timers = _timersToSave;
    }

    /// <summary>
    /// Runs the app on the <see cref="TimerBase.Paused"/> event of the running timers in the settings file once, as
    /// they emit <see cref="TimerBase.Resumed"/> when loaded on startup. Call on exit once the timer windows are closed
    /// and the settings are saved, so the timers to report are final.
    /// </summary>
    public void ReportSavedTimersPaused()
    {
        if (_savedTimersReportedPaused)
        {
            return;
        }

        _savedTimersReportedPaused = true;

        foreach (Timer timer in _savedTimers.Where(static t => t is { Disposed: false, State: TimerState.Running }))
        {
            TimerEventAppManager.Run(nameof(TimerBase.Paused), timer.UpdateTime(), timer);
        }
    }

    private void SettingsSaved(object? sender, EventArgs e)
    {
        if (_timersToSave is null)
        {
            return;
        }

        _savedTimers = _timersToSave;
        _timersToSave = null;
    }

    /// <summary>
    /// Add a new timer.
    /// </summary>
    /// <param name="timer">A <see cref="Timer"/>.</param>
    /// <exception cref="InvalidOperationException">If the <see cref="Timer"/> has already been added.</exception>
    public void Add(Timer timer)
    {
        if (_timers.Contains(timer))
        {
            throw new InvalidOperationException();
        }

        _timers.Insert(0, timer);
        TimerEventAppManager.Bind(timer);
    }

    /// <summary>
    /// Removes a timer.
    /// </summary>
    /// <param name="timer">A <see cref="Timer"/>.</param>
    public void Remove(Timer timer)
    {
        TimerEventAppManager.Unbind(timer);
        _timers.Remove(timer);
    }

    /// <summary>
    /// Stops and removes an existing timer.
    /// </summary>
    /// <param name="timer">A <see cref="Timer"/>.</param>
    /// <exception cref="InvalidOperationException">If the timer had not been added previously or has already been removed.</exception>
    public void StopAndRemove(Timer timer)
    {
        TimerEventAppManager.Unbind(timer);
        timer.Stop();

        if (!_timers.Remove(timer))
        {
            throw new InvalidOperationException();
        }

        timer.Dispose();
    }

    /// <summary>
    /// Stops and removes the <see cref="ResumableTimers"/>. The timers are stopped before removal, so the app is run on
    /// the Stopped events of the running or paused timers.
    /// </summary>
    public void StopAndRemoveResumableTimers()
    {
        foreach (Timer timer in ResumableTimers)
        {
            timer.Stop();
            StopAndRemove(timer);
        }
    }

    /// <summary>
    /// Checks whether at least one timer can be paused.
    /// </summary>
    /// <returns><see langword="true"/> if at least one timer can be paused.</returns>
    public static bool CanPauseAll() =>
        GetPausableTimers(TimerState.Running).Any();

    /// <summary>
    /// Checks whether at least one timer can be resumed.
    /// </summary>
    /// <returns><see langword="true"/> if at least one timer can be resumed.</returns>
    public static bool CanResumeAll() =>
        GetPausableTimers(TimerState.Paused).Any();

    /// <summary>
    /// Toggles the silent mode.
    /// </summary>
    public void ToggleSilentMode()
    {
        SilentMode = !SilentMode;

        if (SilentMode)
        {
            return;
        }

        foreach (TimerWindow timerWindow in GetTimersByState(TimerState.Expired))
        {
            timerWindow.BeginExpirationAnimationAndSound();
        }
    }

    /// <summary>
    /// Pauses all the running timers.
    /// </summary>
    public static void PauseAll() =>
        ForEachPausableTimer(TimerState.Running, static timer => timer.Pause());

    /// <summary>
    /// Resumes all the running timers.
    /// </summary>
    public static void ResumeAll() =>
        ForEachPausableTimer(TimerState.Paused, static timer => timer.Resume());

    /// <summary>
    /// Gets all pausable timers.
    /// </summary>
    /// <param name="state">Timer state.</param>
    /// <returns>Pausable timers in <paramref name="state"/> specified.</returns>
    public static IEnumerable<TimerWindow> GetPausableTimers(TimerState state) =>
        GetTimersByState(state)
            .Where(static timerWindow => timerWindow.Timer.SupportsPause && !timerWindow.Options.LockInterface);

    /// <summary>
    /// Gets timers by state.
    /// </summary>
    /// <param name="state">Timer state.</param>
    /// <returns>Timers in <paramref name="state"/> specified.</returns>
    public static IEnumerable<TimerWindow> GetTimersByState(TimerState state) =>
        Application.Current?.Windows.OfType<TimerWindow>()
            .Where(timerWindow => timerWindow.Timer.State == state)
        ?? [];

    private static void ForEachPausableTimer(TimerState state, Action<Timer> execute)
    {
        foreach (TimerWindow timerWindow in GetPausableTimers(state))
        {
            execute(timerWindow.Timer);
        }
    }

    /// <summary>
    /// Returns a value indicating whether a timer is bound to any <see cref="TimerWindow"/>.</summary>
    /// <param name="timer">A <see cref="Timer"/>.</param>
    /// <returns>A value indicating whether the timer is bound to any <see cref="TimerWindow"/>.</returns>
    private static bool IsBoundToWindow(Timer timer)
    {
        return Application.Current?.Windows.OfType<TimerWindow>().Any(w => ReferenceEquals(w.Timer, timer)) == true;
    }
}