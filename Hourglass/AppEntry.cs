// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AppEntry.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Managers;
using Hourglass.Properties;
using Hourglass.Timing;
using Hourglass.Windows;

using Microsoft.VisualBasic.ApplicationServices;

using StartupEventArgs = Microsoft.VisualBasic.ApplicationServices.StartupEventArgs;

namespace Hourglass;

/// <summary>
/// Handles application start up, command-line arguments, and ensures that only one instance of the application is
/// running at any time.
/// </summary>
public sealed class AppEntry : WindowsFormsApplicationBase
{
    static AppEntry()
    {
        Timeline.DesiredFrameRateProperty.OverrideMetadata(
            typeof(Timeline),
            new FrameworkPropertyMetadata(20));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AppEntry"/> class.
    /// </summary>
    private AppEntry()
    {
        IsSingleInstance = true;
    }

    /// <summary>
    /// The entry point for the application.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    [STAThread]
    public static void Main(string[] args)
    {
        if (CommandLineArguments.ProcessJumpListCommand(args))
        {
            return;
        }

        AppEntry appEntry = new();
        appEntry.Run(args);
    }

    /// <inheritdoc />
    protected override bool OnStartup(StartupEventArgs eventArgs)
    {
        string? configFilePath;
        try
        {
            configFilePath = CommandLineArguments.GetConfigFilePath(eventArgs.CommandLine);
            CopyConfigFile(configFilePath);
        }
        catch (Exception e) when (e is CommandLineArguments.ParseException or IOException or UnauthorizedAccessException)
        {
            CommandLineArguments.ShowUsage(e.Message);
            return false;
        }

        AppManager.Instance.Initialize();

        CommandLineArguments arguments = CommandLineArguments.Parse(eventArgs.CommandLine);
        if (arguments.ShouldShowUsage || arguments.HasParseError)
        {
            CommandLineArguments.ShowUsage(arguments.ParseErrorMessage);
            AppManager.Instance.Dispose();
            return false;
        }

        SetGlobalSettingsFromArguments(arguments);

        Application app = new();
        app.Startup += delegate
        {
            TimerManager.Instance.LoadSavedTimers();
            ShowTimerWindowsForArguments(arguments);
        };
        app.SessionEnding += ExitEventHandler;
        app.Exit += ExitEventHandler;

        app.Run();

        return false;

        static void ExitEventHandler(object sender, EventArgs e)
        {
            if (!AppManager.Instance.Disposed)
            {
                Application.Current.ClearJumpList();

                AppManager.Instance.Persist();
                AppManager.Instance.Dispose();
            }

            // On session ending, the windows are closed and the timers saved after the cleanup above, so the saved
            // timers are reported on the exit only.
            if (e is ExitEventArgs)
            {
                TimerManager.Instance.ReportSavedTimersPaused();
            }

            // On session ending, the windows are closed after the cleanup above, so wait on each call to start the apps
            // run on the timer events raised by the windows closing.
            TimerEventAppManager.WaitForPendingStarts();
        }
    }

    /// <inheritdoc />
    protected override void OnStartupNextInstance(StartupNextInstanceEventArgs eventArgs)
    {
        // This method runs under the execution context of the remoting call that forwarded the command line, which
        // impersonates the caller and carries its principal. Anything started from here, e.g. the DispatcherTimer of
        // a timer, keeps capturing that context and retains the caller's WindowsIdentity, including its token
        // handle, for as long as it runs. Dispatch the work so that it runs under the UI thread's own context.
        IList<string> commandLine = eventArgs.CommandLine;

        using (System.Threading.ExecutionContext.SuppressFlow())
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(() => HandleNextInstanceCommandLine(commandLine));
        }
    }

    /// <summary>
    /// Handles the command-line arguments forwarded by a subsequent instance of the application.
    /// </summary>
    /// <param name="commandLine">Command-line arguments of the subsequent instance.</param>
    private static void HandleNextInstanceCommandLine(IList<string> commandLine)
    {
        CommandLineArguments arguments = CommandLineArguments.Parse(commandLine);
        if (arguments.ShouldShowUsage || arguments.HasParseError)
        {
            CommandLineArguments.ShowUsage(arguments.ParseErrorMessage);
            return;
        }

        if (arguments.HasCopyConfig)
        {
            CommandLineArguments.ShowUsage(Resources.CommandLineArgumentsParseExceptionConfigFileAlreadyRunning);
            return;
        }

        SetGlobalSettingsFromArguments(arguments);

        ShowTimerWindowsForArguments(arguments);
    }

    private static int _openSavedTimersExecuted;

    /// <summary>
    /// Shows a new timer window or windows for all saved timers, depending on whether the <see
    /// cref="CommandLineArguments"/> specify to open saved timers.
    /// </summary>
    /// <param name="arguments">Parsed command-line arguments.</param>
    private static void ShowTimerWindowsForArguments(CommandLineArguments arguments)
    {
        const int executed = 1;

        if (System.Threading.Interlocked.Exchange(ref _openSavedTimersExecuted, executed) != executed &&
            arguments.OpenSavedTimers && TimerManager.Instance.ResumableTimers.Any())
        {
            ShowSavedTimerWindows(arguments);
            ShowNewTimerWindows();
        }
        else
        {
            ShowNewTimerWindows(arguments is { PauseAll: false, ResumeAll: false });
        }

        if (arguments.PauseAll)
        {
            TimerManager.PauseAll();
        }

        if (arguments.ResumeAll)
        {
            TimerManager.ResumeAll();
        }

        void ShowNewTimerWindows(bool forceNew = false)
        {
            IEnumerable<TimerStart?> timerStarts = arguments.TimerStart;

            if (forceNew)
            {
                timerStarts = timerStarts.DefaultIfEmpty(null);
            }

            WindowSize windowSize = arguments.GetWindowSize();

            foreach (TimerStart? timerStart in timerStarts)
            {
                ShowNewTimerWindow(arguments, timerStart, windowSize);
                windowSize = windowSize.Offset();
            }
        }
    }

    /// <summary>
    /// Shows a new timer window. The window will run the <see cref="TimerStart"/> specified in the <see
    /// cref="CommandLineArguments"/>, or it will display in input mode if there is no <see cref="TimerStart"/>.
    /// </summary>
    /// <param name="arguments">Parsed command-line arguments.</param>
    /// <param name="timerStart">Timer start.</param>
    /// <param name="windowSize">The size, position, and state of the window.</param>
    private static void ShowNewTimerWindow(CommandLineArguments arguments, TimerStart? timerStart, WindowSize windowSize)
    {
        TimerWindow window = new(timerStart, arguments.StartTime);
        window.Options.Set(arguments.GetTimerOptions());
        window.Restore(windowSize, RestoreOptions.AllowMinimized);
        window.Show();

        if (timerStart is null || window.WindowState != WindowState.Minimized)
        {
            window.BringToFrontAndActivate();
        }
    }

    /// <summary>
    /// Shows windows for all saved timers.
    /// </summary>
    /// <param name="arguments">Parsed command-line arguments.</param>
    private static void ShowSavedTimerWindows(CommandLineArguments arguments)
    {
        foreach (Timer savedTimer in TimerManager.Instance.ResumableTimers)
        {
            TimerWindow window = new();

            window.Restore(savedTimer.Options.WindowSize ?? arguments.GetWindowSize(), RestoreOptions.AllowMinimized);

            window.Show(savedTimer);
        }
    }

    /// <summary>
    /// Sets global options from parsed command-line arguments.
    /// </summary>
    /// <param name="arguments">Parsed command-line arguments.</param>
    private static void SetGlobalSettingsFromArguments(CommandLineArguments arguments)
    {
        Settings.Default.ShowInNotificationArea = arguments.ShowInNotificationArea;
        Settings.Default.HideFromTaskbar = arguments.HideFromTaskbar;
        Settings.Default.OpenSavedTimersOnStartup = arguments.OpenSavedTimers;
        Settings.Default.SaveTimerOnClosing = arguments.SaveTimerOnClosing;
        Settings.Default.Prefer24HourTime = arguments.Prefer24HourTime;
        Settings.Default.ActivateNextWindow = arguments.ActivateNextWindow;
        Settings.Default.CascadeWindows = arguments.CascadeWindows;
        Settings.Default.OrderByTitleFirst = arguments.OrderByTitleFirst;
        Settings.Default.DigitalClockTime = arguments.DigitalClockTime;
    }

    /// <summary>
    /// Copies the specified config file over the current settings file, if the paths differ.
    /// </summary>
    /// <param name="configFilePath">The path to the config file, or <see langword="null"/> to do nothing.</param>
    private static void CopyConfigFile(string? configFilePath)
    {
        if (configFilePath is null)
        {
            return;
        }

        string settingsFilePath = SettingsManager.GetSettingsFilePath();

        if (string.Equals(Path.GetFullPath(configFilePath), Path.GetFullPath(settingsFilePath), StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string? settingsDirectory = Path.GetDirectoryName(settingsFilePath);
        if (settingsDirectory is not null)
        {
            Directory.CreateDirectory(settingsDirectory);
        }

        File.Copy(configFilePath, settingsFilePath, true);
    }
}