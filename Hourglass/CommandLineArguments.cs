// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CommandLineArguments.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;

using Hourglass.Extensions;
using Hourglass.Managers;
using Hourglass.Parsing;
using Hourglass.Properties;
using Hourglass.Timing;
using Hourglass.Windows;

namespace Hourglass;

/// <summary>
/// Parsed command-line arguments.
/// </summary>
public sealed partial class CommandLineArguments
{
    public static readonly uint JumpListMsg = RegisterWindowMessage("Hourglass-604573a4-061e-49ee-91aa-29d62f7657a1");

    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string lpString);

    [GeneratedRegex(@"\bauto\b")]
    private static partial Regex AutoRegex();

    /// <summary>
    /// Gets the command-line usage for this application.
    /// </summary>
    public static string Usage
    {
        get
        {
            string executableFileName = Path.GetFileName(Environment.ProcessPath) ?? "hourglass.exe";
            return Resources.Usage.Replace("hourglass.exe", executableFileName.ToLowerInvariant());
        }
    }

    /// <summary>
    /// Gets a value indicating whether the command-line arguments were not successfully parsed.
    /// </summary>
    public bool HasParseError { get; private set; }

    /// <summary>
    /// Gets an error message if the command-line arguments were not successfully parsed, or <see langword="null"/> otherwise.
    /// </summary>
    public string? ParseErrorMessage { get; private set; }

    /// <summary>
    /// Gets a value indicating whether command-line usage information should be shown to the user.
    /// </summary>
    public bool ShouldShowUsage { get; private set; }

    /// <summary>
    /// Gets a <see cref="TimerStart"/> values, or empty if no time was specified on the command line.
    /// </summary>
    public IEnumerable<TimerStart> TimerStart { get; private set; } = [];

    /// <summary>
    /// Gets the date-time <see cref="TimerStart"/> the timer counts from, or <see langword="null"/> to start the timer now.
    /// </summary>
    public TimerStart? StartTime { get; private set; }

    /// <summary>
    /// Gets a user-specified title for the timer.
    /// </summary>
    public string? Title { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should always be displayed on top of other windows.
    /// </summary>
    public bool AlwaysOnTop { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should be in full-screen mode.
    /// </summary>
    public bool IsFullScreen { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to prompt the user before closing the timer window if the timer is running.
    /// </summary>
    public bool PromptOnExit { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to show progress in the taskbar.
    /// </summary>
    public bool ShowProgressInTaskbar { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to keep the computer awake while the timer is running.
    /// </summary>
    public bool DoNotKeepComputerAwake { get; private set; }

    /// <summary>
    /// Gets a value indicating whether an icon for the app should be visible in the notification area of the
    /// taskbar.
    /// </summary>
    public bool ShowInNotificationArea { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should be hidden from the taskbar. Applies only if
    /// <see cref="ShowInNotificationArea"/> is <see langword="true"/>.
    /// </summary>
    public bool HideFromTaskbar { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to reverse the progress bar (count backwards).
    /// </summary>
    public bool ReverseProgressBar { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to display time in the digital clock format.
    /// </summary>
    public bool DigitalClockTime { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to show the time elapsed rather than the time left.
    /// </summary>
    public bool ShowTimeElapsed { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to show the trigger time.
    /// </summary>
    public bool ShowTriggerTime { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to show the iteration of the timer in the window title.
    /// </summary>
    public bool ShowIteration { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to reset the expired timer when the timer window switches to the input
    /// mode, for example when the user clicks the expired timer window.
    /// </summary>
    public bool ResetExpiredTimer { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to loop the timer continuously.
    /// </summary>
    public bool LoopTimer { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to pause before loop the timer continuously.
    /// </summary>
    public bool PauseBeforeLoopTimer { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to start the timer in a paused state.
    /// </summary>
    public bool StartPaused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should be brought to the top of other windows when the
    /// timer expires.
    /// </summary>
    public bool PopUpWhenExpired { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should be closed when the timer expires.
    /// </summary>
    public bool CloseWhenExpired { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window should be minimized when the timer expires.
    /// </summary>
    public bool MinimizeWhenExpired { get; private set; }

    /// <summary>
    /// Gets a value indicating whether Windows should be shut down when the timer expires.
    /// </summary>
    public bool ShutDownWhenExpired { get; private set; }

    /// <summary>
    /// Gets the theme of the timer window.
    /// </summary>
    public Theme? Theme { get; private set; }

    /// <summary>
    /// Gets the sound to play when the timer expires, or <see langword="null"/> if no sound is to be played.
    /// </summary>
    public Sound? Sound { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sound that plays when the timer expires should be looped until stopped
    /// by the user.
    /// </summary>
    public bool LoopSound { get; private set; }

    /// <summary>
    /// Gets a value indicating whether all saved timers should be opened when the application starts.
    /// </summary>
    public bool OpenSavedTimers { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a timer should be saved on closing.
    /// </summary>
    public bool SaveTimerOnClosing { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to prefer interpreting time of day values as 24-hour time.
    /// </summary>
    public bool Prefer24HourTime { get; private set; }

    /// <summary>
    /// Order timers by the title first.
    /// </summary>
    public bool OrderByTitleFirst { get; private set; }

    /// <summary>
    /// Gets a value indicating what information to display in the timer window title.
    /// </summary>
    public WindowTitleMode WindowTitleMode { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the timer window title bar is hidden.
    /// </summary>
    public bool HideWindowTitleBar { get; private set; }

    /// <summary>
    /// Gets the timer window opacity, in percent.
    /// </summary>
    public int Opacity { get; private set; }

    /// <summary>
    /// Gets a value that indicates whether the timer window is restored, minimized, or maximized.
    /// </summary>
    public WindowState WindowState { get; private set; }

    /// <summary>
    /// Gets the window's <see cref="Window.WindowState"/> before the window was minimized.
    /// </summary>
    public WindowState RestoreWindowState { get; private init; }

    /// <summary>
    /// Gets the size and location of the window.
    /// </summary>
    public Rect WindowBounds { get; private set; }

    /// <summary>
    /// Gets a value indicating whether space separated timer command-line arguments should be processed individually.
    /// </summary>
    public bool MultiTimers { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the user interface should be locked, preventing the user from taking any
    /// action until the timer expires.
    /// </summary>
    public bool LockInterface { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to activate next window when minimized or closed.
    /// </summary>
    public bool ActivateNextWindow { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to open new timer windows slightly offset from the previous one.
    /// </summary>
    public bool CascadeWindows { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="WindowBounds"/> location is taken from a sibling window,
    /// in which case it is offset by <see cref="GetWindowSize"/> if <see cref="CascadeWindows"/> is <see langword="true"/>.
    /// </summary>
    private bool IsSiblingWindowLocation { get; set; }

    /// <summary>
    /// Gets a value indicating whether to execute pause all command.
    /// </summary>
    public bool PauseAll { get; private set; }

    /// <summary>
    /// Gets a value indicating whether to execute resume all command.
    /// </summary>
    public bool ResumeAll { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a copy-config option was specified on the command line.
    /// </summary>
    public bool HasCopyConfig { get; private set; }

    private const string CopyConfigCommand     = "--copy-config";
    private const string CopyConfigShortSwitch = "-cf";
    private const string CopyConfigSlashSwitch = "/cf";

    private const string JumpListCommand = "jump-list";

    /// <summary>
    /// Creates a command-line argument string for a jump list entry task.
    /// </summary>
    /// <param name="handle">
    /// The handle of the window associated with the jump list entry.
    /// </param>
    /// <param name="index">
    /// The index of the jump list entry task.
    /// </param>
    /// <returns>
    /// A formatted command-line argument string for the jump list entry task.
    /// </returns>
    public static string CreateJumpListCommandLine(IntPtr handle, int index) =>
        $"{JumpListCommand} {handle.ToString("X")} {index:X}";

    /// <summary>
    /// Processes a command from the jump list.
    /// </summary>
    /// <param name="args">The command-line arguments passed to the application.</param>
    /// <returns>
    /// <see langword="true"/> if the command was successfully processed; otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>
    /// This method expects the command-line arguments to contain exactly three elements,
    /// where the first element must be "jump-list". If the arguments do not meet this
    /// requirement, the method returns <see langword="false"/>.
    /// </remarks>
    public static bool ProcessJumpListCommand(string[] args)
    {
        if (args.Length != 3 || args.FirstOrDefault() != JumpListCommand)
        {
            return false;
        }

        NativeMethods.SendMessage(StringToIntPtr(args[1]), JumpListMsg, StringToIntPtr(args[2]), IntPtr.Zero);

        return true;

        static IntPtr StringToIntPtr(string arg) =>
            IntPtr.Size == 8
                ? new(long.Parse(arg, NumberStyles.HexNumber))
                : new IntPtr(int.Parse(arg, NumberStyles.HexNumber));
    }

    /// <summary>
    /// Extracts the config file path from the <c>--copy-config</c> command-line argument, if present.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>The config file path, or <see langword="null"/> if the argument is not present.</returns>
    /// <exception cref="ParseException">If the config file path is missing or the file does not exist.</exception>
    public static string? GetConfigFilePath(IList<string> args)
    {
        for (int i = 0; i < args.Count; i++)
        {
            string arg = args[i];

            if (arg is not (CopyConfigCommand or CopyConfigShortSwitch or CopyConfigSlashSwitch))
            {
                continue;
            }

            if (i + 1 >= args.Count || IsSwitch(args[i + 1]))
            {
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionMissingValueForSwitchFormatString,
                    arg);

                throw new ParseException(message);
            }

            string configFilePath = args[i + 1];

            if (!File.Exists(configFilePath))
            {
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionConfigFileNotFoundFormatString,
                    configFilePath);

                throw new ParseException(message);
            }

            return configFilePath;
        }

        return null;
    }

    /// <summary>
    /// Parses command-line arguments.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>A <see cref="CommandLineArguments"/> object.</returns>
    public static CommandLineArguments Parse(IList<string> args)
    {
        try
        {
            return GetCommandLineArguments(args);
        }
        catch (ParseException e)
        {
            return new()
            {
                HasParseError = true,
                ParseErrorMessage = e.Message
            };
        }
    }

    /// <summary>
    /// Shows the command-line usage of this application in a window.
    /// </summary>
    /// <param name="errorMessage">An error message to display (optional).</param>
    public static void ShowUsage(string? errorMessage = null)
    {
        UsageDialog.ShowOrActivate(errorMessage);
    }

    /// <summary>
    /// Returns the <see cref="TimerOptions"/> specified in the parsed command-line arguments.
    /// </summary>
    /// <returns>The <see cref="TimerOptions"/> specified in the parsed command-line arguments.</returns>
    public TimerOptions GetTimerOptions()
    {
        return new()
        {
            Title = Title,
            AlwaysOnTop = AlwaysOnTop,
            PromptOnExit = PromptOnExit,
            ShowProgressInTaskbar = ShowProgressInTaskbar,
            DoNotKeepComputerAwake = DoNotKeepComputerAwake,
            ReverseProgressBar = ReverseProgressBar,
            DigitalClockTime = DigitalClockTime,
            ShowTimeElapsed = ShowTimeElapsed,
            ShowTriggerTime = ShowTriggerTime,
            ShowIteration = ShowIteration,
            ResetExpiredTimer = ResetExpiredTimer,
            LoopTimer = LoopTimer,
            PauseBeforeLoopTimer = PauseBeforeLoopTimer,
            StartPaused = StartPaused,
            PopUpWhenExpired = PopUpWhenExpired,
            CloseWhenExpired = CloseWhenExpired,
            MinimizeWhenExpired = MinimizeWhenExpired,
            ShutDownWhenExpired = ShutDownWhenExpired,
            Theme = Theme,
            Sound = Sound,
            LoopSound = LoopSound,
            // HideWindowTitleBar must be set before WindowTitleMode, which overrides it for the obsolete None mode.
            HideWindowTitleBar = HideWindowTitleBar,
            WindowTitleMode = WindowTitleMode,
            Opacity = Opacity,
            WindowSize = GetWindowSize(),
            LockInterface = LockInterface
        };
    }

    /// <summary>
    /// Returns the <see cref="WindowSize"/> specified in the parsed command-line arguments.
    /// </summary>
    /// <remarks>
    /// The <see cref="WindowSize"/> is offset slightly from the sibling window it is taken from, if any, when <see
    /// cref="Settings.CascadeWindows"/> is <see langword="true"/>.
    /// </remarks>
    /// <returns>The <see cref="WindowSize"/> specified in the parsed command-line arguments.</returns>
    public WindowSize GetWindowSize()
    {
        WindowSize windowSize = new(
            WindowBounds,
            WindowState,
            RestoreWindowState,
            IsFullScreen);

        return IsSiblingWindowLocation ? windowSize.Offset() : windowSize;
    }

    /// <summary>
    /// Returns a <see cref="CommandLineArguments"/> instance based on the most recent options.
    /// </summary>
    /// <returns>A <see cref="CommandLineArguments"/> instance based on the most recent options.</returns>
    private static CommandLineArguments GetArgumentsFromMostRecentOptions()
    {
        TimerOptions options = TimerOptionsManager.Instance.MostRecentOptions;
        WindowSize windowSize = GetMostRecentWindowSize(out bool isSiblingWindowSize);

        return new()
        {
            Title = null,
            AlwaysOnTop = options.AlwaysOnTop,
            IsFullScreen = windowSize.IsFullScreen,
            PromptOnExit = options.PromptOnExit,
            ShowProgressInTaskbar = options.ShowProgressInTaskbar,
            DoNotKeepComputerAwake = options.DoNotKeepComputerAwake,
            ReverseProgressBar = options.ReverseProgressBar,
            DigitalClockTime = options.DigitalClockTime,
            ShowTimeElapsed = options.ShowTimeElapsed,
            ShowTriggerTime = options.ShowTriggerTime,
            ShowIteration = options.ShowIteration,
            ResetExpiredTimer = options.ResetExpiredTimer,
            ShowInNotificationArea = Settings.Default.ShowInNotificationArea,
            HideFromTaskbar = Settings.Default.HideFromTaskbar,
            LoopTimer = options.LoopTimer,
            PauseBeforeLoopTimer = options.PauseBeforeLoopTimer,
            PopUpWhenExpired = options.PopUpWhenExpired,
            CloseWhenExpired = options.CloseWhenExpired,
            MinimizeWhenExpired = options.MinimizeWhenExpired,
            ShutDownWhenExpired = options.ShutDownWhenExpired,
            Theme = options.Theme,
            Sound = options.Sound,
            LoopSound = options.LoopSound,
            OpenSavedTimers = Settings.Default.OpenSavedTimersOnStartup,
            SaveTimerOnClosing = Settings.Default.SaveTimerOnClosing,
            Prefer24HourTime = Settings.Default.Prefer24HourTime,
            ActivateNextWindow = Settings.Default.ActivateNextWindow,
            CascadeWindows = Settings.Default.CascadeWindows,
            OrderByTitleFirst = Settings.Default.OrderByTitleFirst,
            WindowTitleMode = options.WindowTitleMode,
            HideWindowTitleBar = options.HideWindowTitleBar,
            Opacity = options.Opacity,
            WindowState = windowSize.WindowState != WindowState.Minimized ? windowSize.WindowState : windowSize.RestoreWindowState,
            RestoreWindowState = windowSize.RestoreWindowState,
            WindowBounds = windowSize.RestoreBounds,
            IsSiblingWindowLocation = isSiblingWindowSize,
            LockInterface = options.LockInterface
        };
    }

    /// <summary>
    /// Returns a <see cref="CommandLineArguments"/> instance based on the factory default settings.
    /// </summary>
    /// <returns>A <see cref="CommandLineArguments"/> instance based on the factory default settings.</returns>
    private static CommandLineArguments GetArgumentsFromFactoryDefaults()
    {
        TimerOptions defaultOptions = new();

        WindowSize mostRecentWindowSize = GetMostRecentWindowSize(out bool isSiblingWindowSize);
        Rect defaultWindowBounds = defaultOptions.WindowSize?.RestoreBounds ?? new(new(InterfaceScaler.BaseWindowWidth, InterfaceScaler.BaseWindowHeight));
        Rect defaultWindowBoundsWithLocation = mostRecentWindowSize.RestoreBounds.Merge(defaultWindowBounds);

        return new()
        {
            Title = defaultOptions.Title,
            AlwaysOnTop = defaultOptions.AlwaysOnTop,
            IsFullScreen = defaultOptions.WindowSize?.IsFullScreen == true,
            PromptOnExit = defaultOptions.PromptOnExit,
            ShowProgressInTaskbar = defaultOptions.ShowProgressInTaskbar,
            DoNotKeepComputerAwake = defaultOptions.DoNotKeepComputerAwake,
            ReverseProgressBar = defaultOptions.ReverseProgressBar,
            DigitalClockTime = defaultOptions.DigitalClockTime,
            ShowTimeElapsed = defaultOptions.ShowTimeElapsed,
            ShowTriggerTime = defaultOptions.ShowTriggerTime,
            ShowIteration = defaultOptions.ShowIteration,
            ResetExpiredTimer = defaultOptions.ResetExpiredTimer,
            ShowInNotificationArea = false,
            HideFromTaskbar = false,
            LoopTimer = defaultOptions.LoopTimer,
            PauseBeforeLoopTimer = defaultOptions.PauseBeforeLoopTimer,
            PopUpWhenExpired = defaultOptions.PopUpWhenExpired,
            CloseWhenExpired = defaultOptions.CloseWhenExpired,
            MinimizeWhenExpired = defaultOptions.MinimizeWhenExpired,
            ShutDownWhenExpired = defaultOptions.ShutDownWhenExpired,
            Theme = defaultOptions.Theme,
            Sound = defaultOptions.Sound,
            LoopSound = defaultOptions.LoopSound,
            OpenSavedTimers = false,
            SaveTimerOnClosing = true,
            Prefer24HourTime = false,
            ActivateNextWindow = true,
            CascadeWindows = false,
            OrderByTitleFirst = false,
            WindowTitleMode = WindowTitleMode.ApplicationName,
            HideWindowTitleBar = defaultOptions.HideWindowTitleBar,
            Opacity = defaultOptions.Opacity,
            WindowState = defaultOptions.WindowSize?.WindowState ?? WindowState.Normal,
            RestoreWindowState = defaultOptions.WindowSize?.RestoreWindowState ?? WindowState.Normal,
            WindowBounds = defaultWindowBoundsWithLocation,
            IsSiblingWindowLocation = isSiblingWindowSize,
            LockInterface = defaultOptions.LockInterface
        };
    }

    /// <summary>
    /// Returns the most recent <see cref="WindowSize"/>.
    /// </summary>
    /// <param name="isSiblingWindowSize">A value indicating whether the most recent <see cref="WindowSize"/> is
    /// taken from a sibling window rather than from the settings.</param>
    /// <returns>The most recent <see cref="WindowSize"/>.</returns>
    private static WindowSize GetMostRecentWindowSize(out bool isSiblingWindowSize)
    {
        WindowSize? windowSizeFromSettings = Settings.Default.WindowSize;
        WindowSize? windowSizeFromSibling = WindowSize.FromWindowOfType<TimerWindow>();
        isSiblingWindowSize = windowSizeFromSibling is not null;
        return windowSizeFromSibling ?? windowSizeFromSettings ?? new WindowSize();
    }

    /// <summary>
    /// Parses command-line arguments.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>The parsed command-line arguments.</returns>
    /// <exception cref="ParseException">If the command-line arguments could not be parsed.</exception>
    private static CommandLineArguments GetCommandLineArguments(IEnumerable<string> args)
    {
        CommandLineArguments argumentsBasedOnMostRecentOptions = GetArgumentsFromMostRecentOptions();
        CommandLineArguments argumentsBasedOnFactoryDefaults = GetArgumentsFromFactoryDefaults();
        bool useFactoryDefaults = false;

        HashSet<string> specifiedSwitches = [];
        Queue<string> remainingArgs = new(args);
        while (remainingArgs.Count > 0)
        {
            string arg = remainingArgs.Dequeue();

            switch (arg)
            {
                // Commands.

                case "pause":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "pause");
                    ThrowIfDuplicateSwitch(specifiedSwitches, "resume");

                    argumentsBasedOnMostRecentOptions.PauseAll = true;
                    argumentsBasedOnFactoryDefaults.PauseAll = true;
                    break;

                case "resume":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "resume");
                    ThrowIfDuplicateSwitch(specifiedSwitches, "pause");

                    argumentsBasedOnMostRecentOptions.ResumeAll = true;
                    argumentsBasedOnFactoryDefaults.ResumeAll = true;
                    break;

                // Options.

                case "--title":
                case "-t":
                case "/t":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--title");

                    string title = GetRequiredValue(arg, remainingArgs);

                    argumentsBasedOnMostRecentOptions.Title = title;
                    argumentsBasedOnFactoryDefaults.Title = title;
                    break;

                case "--always-on-top":
                case "-a":
                case "/a":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--always-on-top");

                    bool alwaysOnTop = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.AlwaysOnTop);

                    argumentsBasedOnMostRecentOptions.AlwaysOnTop = alwaysOnTop;
                    argumentsBasedOnFactoryDefaults.AlwaysOnTop = alwaysOnTop;
                    break;

                case "--full-screen":
                case "-f":
                case "/f":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--full-screen");

                    bool isFullScreen = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.IsFullScreen);

                    argumentsBasedOnMostRecentOptions.IsFullScreen = isFullScreen;
                    argumentsBasedOnFactoryDefaults.IsFullScreen = isFullScreen;
                    break;

                case "--prompt-on-exit": // Backward compatibility.
                case "--prompt-on-close":
                case "-o":
                case "/o":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--prompt-on-exit"); // Backward compatibility.
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--prompt-on-close");

                    bool promptOnExit = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.PromptOnExit);

                    argumentsBasedOnMostRecentOptions.PromptOnExit = promptOnExit;
                    argumentsBasedOnFactoryDefaults.PromptOnExit = promptOnExit;
                    break;

                case "--show-progress-in-taskbar":
                case "-y":
                case "/y":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--show-progress-in-taskbar");

                    bool showProgressInTaskbar = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ShowProgressInTaskbar);

                    argumentsBasedOnMostRecentOptions.ShowProgressInTaskbar = showProgressInTaskbar;
                    argumentsBasedOnFactoryDefaults.ShowProgressInTaskbar = showProgressInTaskbar;
                    break;

                case "--do-not-keep-awake":
                case "-k":
                case "/k":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--do-not-keep-awake");

                    bool doNotKeepComputerAwake = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.DoNotKeepComputerAwake);

                    argumentsBasedOnMostRecentOptions.DoNotKeepComputerAwake = doNotKeepComputerAwake;
                    argumentsBasedOnFactoryDefaults.DoNotKeepComputerAwake = doNotKeepComputerAwake;
                    break;

                case "--reverse-progress-bar":
                case "-g":
                case "/g":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--reverse-progress-bar");

                    bool reverseProgressBar = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ReverseProgressBar);

                    argumentsBasedOnMostRecentOptions.ReverseProgressBar = reverseProgressBar;
                    argumentsBasedOnFactoryDefaults.ReverseProgressBar = reverseProgressBar;
                    break;

                case "--digital-clock-time":
                case "-c":
                case "/c":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--digital-clock-time");

                    bool digitalClockTime = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.DigitalClockTime);

                    argumentsBasedOnMostRecentOptions.DigitalClockTime = digitalClockTime;
                    argumentsBasedOnFactoryDefaults.DigitalClockTime = digitalClockTime;
                    break;

                case "--show-time-elapsed":
                case "-u":
                case "/u":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--show-time-elapsed");

                    bool showTimeElapsed = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ShowTimeElapsed);

                    argumentsBasedOnMostRecentOptions.ShowTimeElapsed = showTimeElapsed;
                    argumentsBasedOnFactoryDefaults.ShowTimeElapsed = showTimeElapsed;
                    break;

                case "--show-trigger-time":
                case "-st":
                case "/st":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--show-trigger-time");

                    bool showTriggerTime = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ShowTriggerTime);

                    argumentsBasedOnMostRecentOptions.ShowTriggerTime = showTriggerTime;
                    argumentsBasedOnFactoryDefaults.ShowTriggerTime = showTriggerTime;
                    break;

                case "--show-iteration":
                case "-si":
                case "/si":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--show-iteration");

                    bool showIteration = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ShowIteration);

                    argumentsBasedOnMostRecentOptions.ShowIteration = showIteration;
                    argumentsBasedOnFactoryDefaults.ShowIteration = showIteration;
                    break;

                case "--reset-expired-timer":
                case "-rt":
                case "/rt":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--reset-expired-timer");

                    bool resetExpiredTimer = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ResetExpiredTimer);

                    argumentsBasedOnMostRecentOptions.ResetExpiredTimer = resetExpiredTimer;
                    argumentsBasedOnFactoryDefaults.ResetExpiredTimer = resetExpiredTimer;
                    break;

                case "--show-in-notification-area":
                case "-n":
                case "/n":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--show-in-notification-area");

                    bool showInNotificationArea = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ShowInNotificationArea);

                    argumentsBasedOnMostRecentOptions.ShowInNotificationArea = showInNotificationArea;
                    argumentsBasedOnFactoryDefaults.ShowInNotificationArea = showInNotificationArea;
                    break;

                case "--hide-from-taskbar":
                case "-hw":
                case "/hw":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--hide-from-taskbar");

                    bool hideFromTaskbar = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.HideFromTaskbar);

                    argumentsBasedOnMostRecentOptions.HideFromTaskbar = hideFromTaskbar;
                    argumentsBasedOnFactoryDefaults.HideFromTaskbar = hideFromTaskbar;
                    break;

                case "--loop-timer":
                case "-l":
                case "/l":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--loop-timer");

                    bool loopTimer = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.LoopTimer);

                    argumentsBasedOnMostRecentOptions.LoopTimer = loopTimer;
                    argumentsBasedOnFactoryDefaults.LoopTimer = loopTimer;
                    break;

                case "--pause-after-loop-timer":
                case "-pl":
                case "/pl":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--pause-after-loop-timer");

                    bool pauseBeforeLoopTimer = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.PauseBeforeLoopTimer);

                    argumentsBasedOnMostRecentOptions.PauseBeforeLoopTimer = pauseBeforeLoopTimer;
                    argumentsBasedOnFactoryDefaults.PauseBeforeLoopTimer = pauseBeforeLoopTimer;
                    break;

                case "--start-paused":
                case "-sp":
                case "/sp":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--start-paused");

                    bool startPaused = GetBoolValue(
                        arg,
                        remainingArgs);

                    argumentsBasedOnMostRecentOptions.StartPaused = startPaused;
                    argumentsBasedOnFactoryDefaults.StartPaused = startPaused;
                    break;

                case "--start-time":
                case "-ss":
                case "/ss":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--start-time");

                    string startTimeValue = GetRequiredValue(arg, remainingArgs);

                    Settings.Default.Prefer24HourTime = argumentsBasedOnMostRecentOptions.Prefer24HourTime; // Required for parsing.

                    Timing.TimerStart? startTime = Timing.TimerStart.FromString(startTimeValue);
                    if (startTime is null || !startTime.TryGetStartTime(DateTime.Now, out _))
                    {
                        string message = string.Format(
                            Resources.ResourceManager.GetEffectiveProvider(),
                            Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                            arg,
                            startTimeValue);

                        throw new ParseException(message);
                    }

                    argumentsBasedOnMostRecentOptions.StartTime = startTime;
                    argumentsBasedOnFactoryDefaults.StartTime = startTime;
                    break;

                case "--pop-up-when-expired":
                case "-p":
                case "/p":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--pop-up-when-expired");

                    bool popUpWhenExpired = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.PopUpWhenExpired);

                    argumentsBasedOnMostRecentOptions.PopUpWhenExpired = popUpWhenExpired;
                    argumentsBasedOnFactoryDefaults.PopUpWhenExpired = popUpWhenExpired;
                    break;

                case "--close-when-expired":
                case "-e":
                case "/e":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--close-when-expired");

                    bool closeWhenExpired = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.CloseWhenExpired);

                    argumentsBasedOnMostRecentOptions.CloseWhenExpired = closeWhenExpired;
                    argumentsBasedOnFactoryDefaults.CloseWhenExpired = closeWhenExpired;
                    break;

                case "--minimize-when-expired":
                case "-em":
                case "/em":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--minimize-when-expired");

                    bool minimizeWhenExpired = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.MinimizeWhenExpired);

                    argumentsBasedOnMostRecentOptions.MinimizeWhenExpired = minimizeWhenExpired;
                    argumentsBasedOnFactoryDefaults.MinimizeWhenExpired = minimizeWhenExpired;
                    break;

                case "--shut-down-when-expired":
                case "-x":
                case "/x":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--shut-down-when-expired");

                    bool shutDownWhenExpired = GetBoolValue(
                        arg,
                        remainingArgs);

                    argumentsBasedOnMostRecentOptions.ShutDownWhenExpired = shutDownWhenExpired;
                    argumentsBasedOnFactoryDefaults.ShutDownWhenExpired = shutDownWhenExpired;
                    break;

                case "--theme":
                case "-m":
                case "/m":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--theme");

                    Theme? theme = GetThemeValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.Theme);

                    argumentsBasedOnMostRecentOptions.Theme = theme;
                    argumentsBasedOnFactoryDefaults.Theme = theme;
                    break;

                case "--sound":
                case "-s":
                case "/s":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--sound");

                    Sound? sound = GetSoundValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.Sound);

                    argumentsBasedOnMostRecentOptions.Sound = sound;
                    argumentsBasedOnFactoryDefaults.Sound = sound;
                    break;

                case "--loop-sound":
                case "-r":
                case "/r":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--loop-sound");

                    bool loopSound = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.LoopSound);

                    argumentsBasedOnMostRecentOptions.LoopSound = loopSound;
                    argumentsBasedOnFactoryDefaults.LoopSound = loopSound;
                    break;

                case "--open-saved-timers":
                case "-v":
                case "/v":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--open-saved-timers");

                    bool openSavedTimers = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.OpenSavedTimers);

                    argumentsBasedOnMostRecentOptions.OpenSavedTimers = openSavedTimers;
                    argumentsBasedOnFactoryDefaults.OpenSavedTimers = openSavedTimers;
                    break;

                case "--save-timer-on-closing":
                case "-sc":
                case "/sc":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--save-timer-on-closing");

                    bool saveTimerOnClosing = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.SaveTimerOnClosing);

                    argumentsBasedOnMostRecentOptions.SaveTimerOnClosing = saveTimerOnClosing;
                    argumentsBasedOnFactoryDefaults.SaveTimerOnClosing = saveTimerOnClosing;
                    break;

                case "--prefer-24h-time":
                case "-j":
                case "/j":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--prefer-24h-time");

                    bool prefer24HourTime = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.Prefer24HourTime);

                    argumentsBasedOnMostRecentOptions.Prefer24HourTime = prefer24HourTime;
                    argumentsBasedOnFactoryDefaults.Prefer24HourTime = prefer24HourTime;
                    break;

                case "--activate-next":
                case "-an":
                case "/an":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--activate-next");

                    bool activateNextWindow = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.ActivateNextWindow);

                    argumentsBasedOnMostRecentOptions.ActivateNextWindow = activateNextWindow;
                    argumentsBasedOnFactoryDefaults.ActivateNextWindow = activateNextWindow;
                    break;

                case "--cascade-windows":
                case "-cw":
                case "/cw":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--cascade-windows");

                    bool cascadeWindows = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.CascadeWindows);

                    argumentsBasedOnMostRecentOptions.CascadeWindows = cascadeWindows;
                    argumentsBasedOnFactoryDefaults.CascadeWindows = cascadeWindows;
                    break;

                case "--order-by-title":
                case "-ot":
                case "/ot":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--order-by-title");

                    bool orderByTitleFirst = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.OrderByTitleFirst);

                    argumentsBasedOnMostRecentOptions.OrderByTitleFirst = orderByTitleFirst;
                    argumentsBasedOnFactoryDefaults.OrderByTitleFirst = orderByTitleFirst;
                    break;

                case "--window-title":
                case "-i":
                case "/i":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--window-title");

                    WindowTitleMode windowTitleMode = GetWindowTitleModeValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.WindowTitleMode);

                    argumentsBasedOnMostRecentOptions.WindowTitleMode = windowTitleMode;
                    argumentsBasedOnFactoryDefaults.WindowTitleMode = windowTitleMode;
                    break;

                case "--hide-window-title":
                case "-ht":
                case "/ht":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--hide-window-title");

                    bool hideWindowTitleBar = GetBoolValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.HideWindowTitleBar);

                    argumentsBasedOnMostRecentOptions.HideWindowTitleBar = hideWindowTitleBar;
                    argumentsBasedOnFactoryDefaults.HideWindowTitleBar = hideWindowTitleBar;
                    break;

                case "--opacity":
                case "-op":
                case "/op":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--opacity");

                    int opacity = GetOpacityValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.Opacity);

                    argumentsBasedOnMostRecentOptions.Opacity = opacity;
                    argumentsBasedOnFactoryDefaults.Opacity = opacity;
                    break;

                case "--window-state":
                case "-w":
                case "/w":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--window-state");

                    WindowState windowState = GetWindowStateValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.WindowState);

                    argumentsBasedOnMostRecentOptions.WindowState = windowState;
                    argumentsBasedOnFactoryDefaults.WindowState = windowState;
                    break;

                case "--window-bounds":
                case "-b":
                case "/b":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--window-bounds");

                    Rect windowBounds = GetRectValue(
                        arg,
                        remainingArgs,
                        argumentsBasedOnMostRecentOptions.WindowBounds);

                    Rect mostRecentWindowBounds = argumentsBasedOnMostRecentOptions.WindowBounds.Merge(windowBounds);

                    // An explicitly specified location is not offset from the sibling window location.
                    bool isSiblingWindowLocation = mostRecentWindowBounds.Location == argumentsBasedOnMostRecentOptions.WindowBounds.Location;

                    argumentsBasedOnMostRecentOptions.WindowBounds = mostRecentWindowBounds;
                    argumentsBasedOnFactoryDefaults.WindowBounds = argumentsBasedOnFactoryDefaults.WindowBounds.Merge(windowBounds);

                    argumentsBasedOnMostRecentOptions.IsSiblingWindowLocation &= isSiblingWindowLocation;
                    argumentsBasedOnFactoryDefaults.IsSiblingWindowLocation &= isSiblingWindowLocation;
                    break;

                case "--multi-timers":
                case "-mt":
                case "/mt":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--multi-timers");

                    bool multiTimers = GetBoolValue(
                        arg,
                        remainingArgs);

                    argumentsBasedOnMostRecentOptions.MultiTimers = multiTimers;
                    argumentsBasedOnFactoryDefaults.MultiTimers = multiTimers;
                    break;

                case "--lock-interface":
                case "-z":
                case "/z":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--lock-interface");

                    bool lockInterface = GetBoolValue(
                        arg,
                        remainingArgs);

                    argumentsBasedOnMostRecentOptions.LockInterface = lockInterface;
                    argumentsBasedOnFactoryDefaults.LockInterface = lockInterface;
                    break;

                case CopyConfigCommand:
                case CopyConfigShortSwitch:
                case CopyConfigSlashSwitch:
                    ThrowIfDuplicateSwitch(specifiedSwitches, CopyConfigCommand);

                    GetRequiredValue(arg, remainingArgs);

                    argumentsBasedOnMostRecentOptions.HasCopyConfig = true;
                    argumentsBasedOnFactoryDefaults.HasCopyConfig = true;
                    break;

                case "--use-factory-defaults":
                case "-d":
                case "/d":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--use-factory-defaults");

                    useFactoryDefaults = true;
                    break;

                case "--help":
                case "-h":
                case "-?":
                case "/h":
                case "/?":
                    ThrowIfDuplicateSwitch(specifiedSwitches, "--help");

                    argumentsBasedOnMostRecentOptions.ShouldShowUsage = true;
                    argumentsBasedOnFactoryDefaults.ShouldShowUsage = true;
                    break;

                default:
                    if (IsSwitch(arg))
                    {
                        string message = string.Format(
                            Resources.ResourceManager.GetEffectiveProvider(),
                            Resources.CommandLineArgumentsParseExceptionUnrecognizedSwitchFormatString,
                            arg);

                        throw new ParseException(message);
                    }

                    List<string> inputArgs = [arg, ..remainingArgs];
                    remainingArgs.Clear();

                    Settings.Default.Prefer24HourTime = argumentsBasedOnMostRecentOptions.Prefer24HourTime; // Required for parsing.

                    IEnumerable<TimerStart> timerStart = GetTimerStartValue(inputArgs, argumentsBasedOnMostRecentOptions.MultiTimers).ToArray();

                    argumentsBasedOnMostRecentOptions.TimerStart = timerStart;
                    argumentsBasedOnFactoryDefaults.TimerStart = timerStart;
                    break;
            }
        }

        return useFactoryDefaults ? argumentsBasedOnFactoryDefaults : argumentsBasedOnMostRecentOptions;
    }

    /// <summary>
    /// Returns the next value in <paramref name="remainingArgs"/>.
    /// </summary>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <returns>The next value in <paramref name="remainingArgs"/>.</returns>
    private static string? GetValue(Queue<string> remainingArgs)
    {
        if (remainingArgs.Count > 0 && !IsSwitch(remainingArgs.Peek()))
        {
            string value = remainingArgs.Dequeue();
            return UnescapeValue(value);
        }

        return null;
    }

    /// <summary>
    /// Returns the next value in <paramref name="remainingArgs"/>, or throws an exception if <paramref
    /// name="remainingArgs"/> is empty or the next argument in <paramref name="remainingArgs"/> is a switch.
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <returns>The next value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument in <paramref name="remainingArgs"/> is a switch.</exception>
    private static string GetRequiredValue(string arg, Queue<string> remainingArgs)
    {
        string? value = GetValue(remainingArgs);

        if (value is null)
        {
            string message = string.Format(
                Resources.ResourceManager.GetEffectiveProvider(),
                Resources.CommandLineArgumentsParseExceptionMissingValueForSwitchFormatString,
                arg);

            throw new ParseException(message);
        }

        return value;
    }

    /// <summary>
    /// Returns the next <see cref="bool"/> value in <paramref name="remainingArgs"/>, or throws an exception if
    /// <paramref name="remainingArgs"/> is empty or the next argument is not "on" or "off".
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <returns>The next <see cref="bool"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not "on" or "off".</exception>
    private static bool GetBoolValue(string arg, Queue<string> remainingArgs)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "on":
                return true;

            case "off":
                return false;

            default:
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                    arg,
                    value);

                throw new ParseException(message);
        }
    }

    /// <summary>
    /// Returns the next <see cref="bool"/> value in <paramref name="remainingArgs"/>, or throws an exception if
    /// <paramref name="remainingArgs"/> is empty or the next argument is not "on", "off", or "last".
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="bool"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not "on", "off", or "last".</exception>
    private static bool GetBoolValue(string arg, Queue<string> remainingArgs, bool last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "on":
                return true;

            case "off":
                return false;

            case "last":
                return last;

            default:
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                    arg,
                    value);

                throw new ParseException(message);
        }
    }

    /// <summary>
    /// Returns the next <see cref="Theme"/> value in <paramref name="remainingArgs"/>, or throws an exception if
    /// <paramref name="remainingArgs"/> is empty or the next argument is not "last" or a valid representation of a
    /// <see cref="Theme"/>.
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="Theme"/> value in <paramref name="remainingArgs"/></returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not "last" or a valid representation of a <see cref="Theme"/>.</exception>
    private static Theme? GetThemeValue(string arg, Queue<string> remainingArgs, Theme? last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "last":
                return last;

            default:
                Theme? theme = ThemeManager.Instance.GetThemeByIdentifier(value.ToLowerInvariant()) ??
                               ThemeManager.Instance.GetThemeByName(value, StringComparison.CurrentCultureIgnoreCase);

                if (theme is null)
                {
                    string message = string.Format(
                        Resources.ResourceManager.GetEffectiveProvider(),
                        Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                        arg,
                        value);

                    throw new ParseException(message);
                }

                return theme;
        }
    }

    /// <summary>
    /// Returns the next <see cref="Sound"/> value in <paramref name="remainingArgs"/>, or throws an exception if
    /// <paramref name="remainingArgs"/> is empty or the next argument is not "none", "last", or a valid
    /// representation of a <see cref="Sound"/>.
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="Sound"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">if <paramref name="remainingArgs"/> is empty or the next argument is not "none", "last", or a valid representation of a <see cref="Sound"/>.</exception>
    private static Sound? GetSoundValue(string arg, Queue<string> remainingArgs, Sound? last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "none":
                return null;

            case "last":
                return last;

            default:
                Sound? sound = SoundManager.Instance.GetSoundByName(value, StringComparison.CurrentCultureIgnoreCase);

                if (sound is null)
                {
                    string message = string.Format(
                        Resources.ResourceManager.GetEffectiveProvider(),
                        Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                        arg,
                        value);

                    throw new ParseException(message);
                }

                return sound;
        }
    }

    /// <summary>
    /// Returns the next <see cref="WindowTitleMode"/> value in <paramref name="remainingArgs"/>, or throws an exception if <paramref name="remainingArgs"/> is empty or the next argument is not "app", "left", "elapsed", "title", "input", "trigger", or "last".
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="WindowTitleMode"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not "app", "left", "elapsed", "title", "input", "trigger", or "last".</exception>
    private static WindowTitleMode GetWindowTitleModeValue(string arg, Queue<string> remainingArgs, WindowTitleMode last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "none": // Obsolete. Hides the window title bar and shows the application name instead.
                return WindowTitleMode.None;

            case "app":
                return WindowTitleMode.ApplicationName;

            case "left":
                return WindowTitleMode.TimeLeft;

            case "elapsed":
                return WindowTitleMode.TimeElapsed;

            case "title":
                return WindowTitleMode.TimerTitle;

            case "input":
                return WindowTitleMode.OriginalInput;

            case "trigger":
                return WindowTitleMode.TriggerTime;

            case "left+title":
                return WindowTitleMode.TimeLeftPlusTimerTitle;

            case "elapsed+title":
                return WindowTitleMode.TimeElapsedPlusTimerTitle;

            case "input+title":
                return WindowTitleMode.OriginalInputPlusTimerTitle;

            case "trigger+title":
                return WindowTitleMode.TriggerTimePlusTimerTitle;

            case "title+left":
                return WindowTitleMode.TimerTitlePlusTimeLeft;

            case "title+elapsed":
                return WindowTitleMode.TimerTitlePlusTimeElapsed;

            case "title+input":
                return WindowTitleMode.TimerTitlePlusOriginalInput;

            case "title+trigger":
                return WindowTitleMode.TimerTitlePlusTriggerTime;

            case "last":
                return last;

            default:
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                    arg,
                    value);

                throw new ParseException(message);
        }
    }

    /// <summary>
    /// Returns the next opacity value in <paramref name="remainingArgs"/>, or throws an exception if <paramref name="remainingArgs"/> is empty or the next argument is not an integer from 0 to 100, "opaque", or "last".
    /// </summary>
    /// <remarks>
    /// The opacity value is clamped by <see cref="TimerOptions.ClampOpacity"/>. "opaque" is the same as <see cref="TimerOptions.MaxOpacity"/>.
    /// </remarks>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next opacity value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not an integer from 0 to 100, "opaque", or "last".</exception>
    private static int GetOpacityValue(string arg, Queue<string> remainingArgs, int last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        if (string.Equals(value, "opaque", StringComparison.OrdinalIgnoreCase))
        {
            return TimerOptions.MaxOpacity;
        }

        if (string.Equals(value, "last", StringComparison.OrdinalIgnoreCase))
        {
            return last;
        }

        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int opacity) &&
            opacity is >= 0 and <= TimerOptions.MaxOpacity)
        {
            return TimerOptions.ClampOpacity(opacity);
        }

        string message = string.Format(
            Resources.ResourceManager.GetEffectiveProvider(),
            Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
            arg,
            value);

        throw new ParseException(message);
    }

    /// <summary>
    /// Returns the next <see cref="WindowState"/> value in <paramref name="remainingArgs"/>, or throws an exception if <paramref name="remainingArgs"/> is empty or the next argument is not "normal", "maximized", "minimized", or "last".
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="WindowState"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not "normal", "maximized", "minimized", or "last".</exception>
    private static WindowState GetWindowStateValue(string arg, Queue<string> remainingArgs, WindowState last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        switch (value.ToLowerInvariant())
        {
            case "normal":
                return WindowState.Normal;

            case "maximized":
                return WindowState.Maximized;

            case "minimized":
                return WindowState.Minimized;

            case "last":
                return last;

            default:
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                    arg,
                    value);

                throw new ParseException(message);
        }
    }

    /// <summary>
    /// Returns the next <see cref="Rect"/> value in <paramref name="remainingArgs"/>, or throws an exception if
    /// <paramref name="remainingArgs"/> is empty or the next argument is not a valid representation of a <see
    /// cref="Rect"/>.
    /// </summary>
    /// <param name="arg">The name of the argument for which the value is to be returned.</param>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="last">The value of the argument returned when the user specifies "last".</param>
    /// <returns>The next <see cref="Rect"/> value in <paramref name="remainingArgs"/>.</returns>
    /// <exception cref="ParseException">If <paramref name="remainingArgs"/> is empty or the next argument is not a valid representation of a <see cref="Rect"/>.</exception>
    private static Rect GetRectValue(string arg, Queue<string> remainingArgs, Rect last)
    {
        string value = GetRequiredValue(arg, remainingArgs);

        try
        {
            if (value == "last")
            {
                return last;
            }

            string adjustedValue = AutoRegex().Replace(value, "Infinity");
            return Rect.Parse(adjustedValue);
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            string message = string.Format(
                Resources.ResourceManager.GetEffectiveProvider(),
                Resources.CommandLineArgumentsParseExceptionInvalidValueForSwitchFormatString,
                arg,
                value);

            throw new ParseException(message, ex);
        }
    }

    /// <summary>
    /// Returns the <see cref="TimerStart"/> value corresponding to the concatenation of all <paramref
    /// name="remainingArgs"/>, or throws an exception if the concatenation of all <paramref name="remainingArgs"/>
    /// is not a valid representation of a <see cref="TimerStart"/>.
    /// </summary>
    /// <param name="remainingArgs">The unparsed arguments.</param>
    /// <param name="multiTimers">Treat each timer argument as a separate timer. If the last argument is one or more offsets of the form <c>+&lt;offset&gt;</c> or <c>-&lt;offset&gt;</c> (optionally several, quoted as one argument) and there is more than one argument, they are applied to every timer.</param>
    /// <returns>The <see cref="TimerStart"/> value corresponding to the concatenation of all <paramref name="remainingArgs"/> or individual timer values if <paramref name="multiTimers"/> if <see langword="true"/>.</returns>
    /// <exception cref="ParseException">If the concatenation of all <paramref name="remainingArgs"/> is not a valid representation of a <see cref="TimerStart"/>.</exception>
    private static IEnumerable<TimerStart> GetTimerStartValue(IEnumerable<string> remainingArgs, bool multiTimers)
    {
        if (!multiTimers)
        {
            string value = string.Join(" ", remainingArgs);
            remainingArgs = [ value ];
        }

        List<string> args = remainingArgs.ToList();
        string? trailingOffset = null;

        if (multiTimers && args.Count > 1 && TimerStartToken.TryParseLeadingOffsets(args[args.Count - 1], out _))
        {
            trailingOffset = args[args.Count - 1];
            args.RemoveAt(args.Count - 1);
        }

        foreach (string timer in args)
        {
            string arg = trailingOffset is null ? timer : $"{timer} {trailingOffset}";
            TimerStart? timerStart = Timing.TimerStart.FromString(arg);

            if (timerStart is null)
            {
                string message = string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(),
                    Resources.CommandLineArgumentsParseExceptionInvalidTimerInputFormatString,
                    arg);

                throw new ParseException(message);
            }

            yield return timerStart;
        }
    }

    /// <summary>
    /// Returns a value indicating whether a string is a command-line switch.
    /// </summary>
    /// <remarks>
    /// A switch begins with <c>-</c> or <c>/</c> followed by a letter, or begins with <c>--</c>. Values that
    /// start with <c>-</c> followed by a digit (e.g. negative numbers such as <c>-300,1000,259,159</c>) are not
    /// treated as switches.
    /// </remarks>
    /// <param name="arg">A string.</param>
    /// <returns>A value indicating whether <paramref name="arg"/> is a command-line switch.</returns>
    private static bool IsSwitch(string arg)
    {
        if (arg.Length < 2)
        {
            return false;
        }

        if (arg.StartsWith("--"))
        {
            return true;
        }

        return (arg.StartsWith("-") || arg.StartsWith("/")) && char.IsLetter(arg[1]);
    }

    /// <summary>
    /// Unescapes a command-line value.
    /// </summary>
    /// <remarks>
    /// A value is any command-line argument not beginning with a switch prefix. If the user must specify a
    /// command-line value that begins with <c>-</c> followed by a letter, the user must escape the <c>-</c>
    /// with <c>'</c>.
    /// </remarks>
    /// <param name="value">An escaped value string.</param>
    /// <returns>The unescaped value.</returns>
    private static string UnescapeValue(string value)
    {
        return value.StartsWith("'") ? value.Substring(1) : value;
    }

    /// <summary>
    /// Throws an exception if <paramref name="canonicalSwitch"/> is already in <paramref name="specifiedSwitches"/>,
    /// or otherwise adds <paramref name="canonicalSwitch"/> to <paramref name="specifiedSwitches"/>.
    /// </summary>
    /// <param name="specifiedSwitches">The switch arguments that are already specified.</param>
    /// <param name="canonicalSwitch">The canonical representation of a switch argument.</param>
    private static void ThrowIfDuplicateSwitch(HashSet<string> specifiedSwitches, string canonicalSwitch)
    {
        if (specifiedSwitches.Add(canonicalSwitch))
        {
            return;
        }

        string message = string.Format(
            Resources.ResourceManager.GetEffectiveProvider(),
            Resources.CommandLineArgumentsParseExceptionDuplicateSwitchFormatString,
            canonicalSwitch);

        throw new ParseException(message);
    }

    /// <summary>
    /// Represents an error during <see cref="GetCommandLineArguments"/>.
    /// </summary>
    [Serializable]
    public sealed class ParseException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParseException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ParseException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParseException"/> class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a <see langword="null"/> reference if no inner exception is specified.</param>
        public ParseException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}