using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Hourglass.Extensions;
using Hourglass.Properties;
using Hourglass.Serialization;
using Hourglass.Timing;

namespace Hourglass.Managers;

/// <summary>
/// Runs the user-selected app on the timer events.
/// </summary>
public static class TimerEventAppManager
{
    /// <summary>
    /// The maximum time to wait for the pending app starts on exit.
    /// </summary>
    private static readonly TimeSpan PendingStartsTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// The app starts in the event order, which are chained on the UI thread, so the latest one completes last.
    /// </summary>
    private static Task _pendingStarts = Task.CompletedTask;

    /// <summary>
    /// Gets the timer events the app can be run on, in the order they are shown in the events filter.
    /// </summary>
    public static IReadOnlyList<string> Events { get; } =
    [
        nameof(TimerBase.Started),
        nameof(TimerBase.Restarted),
        nameof(TimerBase.Paused),
        nameof(TimerBase.Resumed),
        nameof(TimerBase.Adjusted),
        nameof(TimerBase.Stopped),
        nameof(TimerBase.Expired)
    ];

    /// <summary>
    /// Gets the default timer events the app is run on, i.e., the default value of the <see
    /// cref="Settings.TimerEventAppEvents"/>, in the <see cref="Events"/> order.
    /// </summary>
    public static IReadOnlyList<string> DefaultEvents =>
        ParseEvents(Settings.Default.Properties[nameof(Settings.TimerEventAppEvents)]?.DefaultValue as string);

    /// <summary>
    /// Parses the comma-separated case-insensitive <see cref="Events"/> names, e.g., the <see
    /// cref="Settings.TimerEventAppEvents"/>. Unknown names are ignored.
    /// </summary>
    /// <param name="events">The comma-separated event names.</param>
    /// <returns>The known events in the <see cref="Events"/> order, or all <see cref="Events"/> if there are no known
    /// events.</returns>
    public static IReadOnlyList<string> ParseEvents(string? events)
    {
        HashSet<string> names = new(
            (events ?? string.Empty).Split(',').Select(static name => name.Trim()),
            StringComparer.OrdinalIgnoreCase);

        string[] parsed = [.. Events.Where(names.Contains)];

        return parsed.Length == 0 ? Events : parsed;
    }

    /// <summary>
    /// Formats the <paramref name="events"/> as the comma-separated event names, e.g., for the <see
    /// cref="Settings.TimerEventAppEvents"/>. Unknown names are ignored.
    /// </summary>
    /// <param name="events">The event names.</param>
    /// <returns>The comma-separated event names in the <see cref="Events"/> order, or all the <see cref="Events"/> names
    /// if none of the <see cref="Events"/> are specified, as both mean all events. An empty string is never returned, as
    /// the empty setting is replaced with its default value, <c>Expired</c>, when loaded.</returns>
    public static string FormatEvents(IEnumerable<string> events)
    {
        HashSet<string> names = new(events, StringComparer.OrdinalIgnoreCase);

        string[] formatted = [.. Events.Where(names.Contains)];

        return string.Join(",", formatted.Length == 0 ? Events : formatted);
    }

    /// <summary>
    /// Gets a value indicating whether the app can be run on the timer events, i.e., it is not paused and its path is
    /// set.
    /// </summary>
    public static bool CanRun =>
        !Settings.Default.TimerEventAppPaused && !string.IsNullOrWhiteSpace(Settings.Default.TimerEventAppPath);

    /// <summary>
    /// Binds the app to the timer events once, even if the timer is already bound.
    /// </summary>
    /// <param name="timer">The timer.</param>
    public static void Bind(Timer timer)
    {
        Unbind(timer);

        timer.Started += TimerStarted;
        timer.Restarted += TimerRestarted;
        timer.Paused += TimerPaused;
        timer.Resumed += TimerResumed;
        timer.Adjusted += TimerAdjusted;
        timer.Stopped += TimerStopped;
        timer.Expired += TimerExpired;
    }

    /// <summary>
    /// Unbinds the app from the timer events.
    /// </summary>
    /// <param name="timer">The timer.</param>
    public static void Unbind(Timer timer)
    {
        timer.Started -= TimerStarted;
        timer.Restarted -= TimerRestarted;
        timer.Paused -= TimerPaused;
        timer.Resumed -= TimerResumed;
        timer.Adjusted -= TimerAdjusted;
        timer.Stopped -= TimerStopped;
        timer.Expired -= TimerExpired;
    }

    private static void TimerStarted(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Started), e.EventTime, (Timer)sender!);

    private static void TimerRestarted(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Restarted), e.EventTime, (Timer)sender!);

    private static void TimerPaused(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Paused), e.EventTime, (Timer)sender!);

    private static void TimerResumed(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Resumed), e.EventTime, (Timer)sender!);

    private static void TimerAdjusted(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Adjusted), e.EventTime, (Timer)sender!);

    private static void TimerStopped(object? sender, TimerEventArgs e)
    {
        // Resetting an expired timer, e.g., with Escape, does not stop a running or paused timer.
        if (e.PreviousState is TimerState.Running or TimerState.Paused)
        {
            Run(nameof(TimerBase.Stopped), e.EventTime, (Timer)sender!);
        }
    }

    private static void TimerExpired(object? sender, TimerEventArgs e) =>
        Run(nameof(TimerBase.Expired), e.EventTime, (Timer)sender!);

    /// <summary>
    /// Runs the app configured in the <see cref="Settings.TimerEventAppPath"/> with the <see
    /// cref="Settings.TimerEventAppArguments"/> placeholders replaced with the timer data, or with the timer data in the
    /// JSON format as the command-line argument if the arguments are empty. Does nothing if the app is paused or does
    /// not exist, the event is not selected in the <see cref="Settings.TimerEventAppEvents"/>, or the arguments are
    /// invalid.
    /// </summary>
    /// <remarks>
    /// The arguments are built synchronously to capture the timer state at the event time, while the app path is
    /// resolved and the app is started in the background in the event order, so the file system is not accessed on the
    /// UI thread. The app existence is not checked, as the process creation simply fails if the app does not exist.
    /// </remarks>
    /// <param name="eventName">The timer event name.</param>
    /// <param name="eventTime">The local time of the timer event.</param>
    /// <param name="timer">The timer.</param>
    public static void Run(string eventName, DateTime eventTime, Timer timer)
    {
        Settings settings = Settings.Default;

        if (!CanRun || !ParseEvents(settings.TimerEventAppEvents).Contains(eventName))
        {
            return;
        }

        string path = settings.TimerEventAppPath;

        bool silent = settings.TimerEventAppSilent;

        try
        {
            string? arguments = TimerEventAppArguments.Build(
                settings.TimerEventAppArguments, eventName, eventTime, TimerReport.Entry.FromTimer(timer), PathExtensions.IsBatchFile(path));

            if (arguments is null)
            {
                return;
            }

            _pendingStarts = _pendingStarts.ContinueWith(_ =>
            {
                try
                {
                    string? fullPath = PathExtensions.GetAppFullPath(path, mustExist: false);

                    if (fullPath is not null)
                    {
                        ProcessExtensions.StartDetached(fullPath, arguments, silent);
                    }
                }
                catch (Exception ex) when (ex.CanBeHandled())
                {
                    // Ignore.
                }
            }, TaskScheduler.Default);
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            // Ignore.
        }
    }

    /// <summary>
    /// Waits for the pending app starts, so the apps run for the timer events raised on exit, e.g., when the windows
    /// are closed.
    /// </summary>
    public static void WaitForPendingStarts()
    {
        try
        {
            _pendingStarts.Wait(PendingStartsTimeout);
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            // Ignore.
        }
    }
}
