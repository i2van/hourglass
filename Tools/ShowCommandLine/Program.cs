using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using KPreisser.UI;

namespace ShowCommandLine;

/// <summary>
/// Shows the raw command line and the arguments as parsed by <c>CommandLineToArgvW</c> in a task dialog.
/// Use it as the app run on timer events to check the arguments that Hourglass passes.
/// </summary>
internal static class Program
{
    private const uint WM_SETICON = 0x0080;
    private const int WM_CLOSE = 0x0010;

    private const int ClipboardRetryTimes = 20;
    private const int ClipboardRetryDelayMilliseconds = 100;

    private static readonly int WM_CLOSE_BY_OTHER_INSTANCE = (int)RegisterWindowMessage("ShowCommandLine.CloseByOtherInstance");

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();

        string commandLine = Environment.CommandLine;
        string[]? arguments = CommandLineToArgs(commandLine, out string? error)?.Skip(1).ToArray();
        string argumentsHeader = arguments is null ? "Arguments" : $"Arguments ({arguments.Length})";
        string argumentLines = arguments is null
            ? $"Error: {error}"
            : arguments.Length == 0
                ? "(none)"
                : string.Join(Environment.NewLine, arguments.Select(static (argument, index) => $"{index + 1}: [{argument}]"));

        string text = $"""
            Command line

            {commandLine}

            {argumentsHeader}

            {argumentLines}
            """;

        using Icon? icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        TaskDialogPage page = new()
        {
            Title = "Show Command Line",
            Instruction = "Command line and arguments",
            Text = text,
            AllowCancel = true,
            CanBeMinimized = true,
            SizeToContent = true,
            CheckBox = new("Co&py to clipboard on close")
        };

        TaskDialogCustomButton closeAllButton = page.CustomButtons.Add("Close &all instances");
        TaskDialogCustomButton closeOthersButton = page.CustomButtons.Add("Close &other instances");
        page.CustomButtons.Add("&Close").DefaultButton = true;

        closeAllButton.Click += static delegate
        {
            CloseOtherInstances();
        };

        closeOthersButton.Click += static (_, e) =>
        {
            CloseOtherInstances();
            e.CancelClose = true;
        };

        TaskDialog dialog = new(page)
        {
            StartupLocation = TaskDialogStartupLocation.CenterScreen
        };

        CloseByOtherInstanceHandler? closeByOtherInstanceHandler = null;

        // The subclass is added after and removed before the task dialog subclass, keeping the subclass chain intact.
        dialog.Opened += delegate
        {
            closeByOtherInstanceHandler = new(dialog.Handle);
            closeByOtherInstanceHandler.Open();
        };

        dialog.Closed += delegate
        {
            try
            {
                closeByOtherInstanceHandler?.Dispose();
            }
            catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
            {
                // The window was subclassed after us and not restored, so the subclass chain is left intact.
            }
        };

        // Copy only when the active window is closed, e.g., with Esc, not when it is closed by another instance.
        dialog.Closing += (_, e) =>
        {
            if (!page.CheckBox.Checked ||
                closeByOtherInstanceHandler?.ClosedByOtherInstance == true ||
                GetForegroundWindow() != dialog.Handle)
            {
                return;
            }

            try
            {
                Clipboard.SetDataObject(text, copy: true, retryTimes: ClipboardRetryTimes, retryDelay: ClipboardRetryDelayMilliseconds);
            }
            catch (ExternalException)
            {
                e.Cancel = true;
                page.Instruction = "The clipboard is busy. Try closing again.";
            }
        };

        if (icon is not null)
        {
            page.Icon = icon;
            dialog.Opened += delegate
            {
                SendMessage(dialog.Handle, WM_SETICON, new IntPtr(1), icon.Handle);
                SendMessage(dialog.Handle, WM_SETICON, IntPtr.Zero, icon.Handle);
            };
        }

        dialog.Show();
    }

    private static void CloseOtherInstances()
    {
        using Process current = Process.GetCurrentProcess();
        foreach (Process process in Process.GetProcessesByName(current.ProcessName).Where(process => process.Id != current.Id))
        {
            using (process)
            {
                try
                {
                    IntPtr mainWindowHandle = process.MainWindowHandle;
                    if (mainWindowHandle != IntPtr.Zero)
                    {
                        PostMessage(mainWindowHandle, WM_CLOSE_BY_OTHER_INSTANCE, IntPtr.Zero, IntPtr.Zero);
                    }
                }
                catch (InvalidOperationException)
                {
                    // The process has exited.
                }
            }
        }
    }

    private static string[]? CommandLineToArgs(string commandLine, out string? error)
    {
        IntPtr argv = CommandLineToArgvW(commandLine, out int argc);
        if (argv == IntPtr.Zero)
        {
            error = new Win32Exception().Message;
            return null;
        }

        error = null;

        try
        {
            string[] args = new string[argc];
            for (int i = 0; i < argc; i++)
            {
                args[i] = Marshal.PtrToStringUni(Marshal.ReadIntPtr(argv, i * IntPtr.Size))!;
            }

            return args;
        }
        finally
        {
            LocalFree(argv);
        }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CommandLineToArgvW(string lpCmdLine, out int pNumArgs);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint RegisterWindowMessage(string lpString);

    /// <summary>
    /// Closes the task dialog like <c>WM_CLOSE</c> on the message posted by another instance and records it.
    /// </summary>
    private sealed class CloseByOtherInstanceHandler(IntPtr handle) : WindowSubclassHandler(handle)
    {
        public bool ClosedByOtherInstance { get; private set; }

        protected override IntPtr WndProc(int msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg != WM_CLOSE_BY_OTHER_INSTANCE || WM_CLOSE_BY_OTHER_INSTANCE == 0)
            {
                return base.WndProc(msg, wParam, lParam);
            }

            ClosedByOtherInstance = true;
            return base.WndProc(WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
