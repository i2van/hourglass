using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShowCommandLine;

/// <summary>
/// Shows the raw command line and the arguments as parsed by <c>CommandLineToArgvW</c> in a task dialog.
/// Use it as the app run on timer events to check the arguments that Hourglass passes.
/// </summary>
internal static partial class Program
{
    private const uint WM_SETICON = 0x0080;
    private const int WM_CLOSE = 0x0010;
    private const int WM_RESTORE_FOREGROUND = 0x8000; // WM_APP

    private const int STARTF_USESHOWWINDOW = 0x00000001;

    private const short SW_SHOWNOACTIVATE = 4;
    private const short SW_SHOWMINNOACTIVE = 7;
    private const short SW_SHOWNA = 8;

    private const int ClipboardRetryTimes = 20;
    private const int ClipboardRetryDelayMilliseconds = 100;

    private static readonly int WM_CLOSE_BY_OTHER_INSTANCE = (int)RegisterWindowMessage("ShowCommandLine.CloseByOtherInstance");

    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();

        var text = CommandLineText.Get();

        using var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        using var dialogIcon = icon is null ? null : new TaskDialogIcon(icon);

        var closeAllButton = new TaskDialogButton("Close &all instances");
        var closeOthersButton = new TaskDialogButton("Close &other instances", allowCloseDialog: false);
        var closeButton = new TaskDialogButton("&Close");

        // The button is not shown, but it is clicked when the dialog is closed, e.g., with Esc.
        var cancelButton = TaskDialogButton.Cancel;
        cancelButton.Visible = false;

        var page = new TaskDialogPage
        {
            Caption = "Show Command Line",
            Heading = "Command line and arguments",
            Text = text,
            Icon = dialogIcon,
            AllowCancel = true,
            AllowMinimize = true,
            SizeToContent = true,
            Verification = new("Co&py to clipboard on close"),
            Buttons = { closeAllButton, closeOthersButton, closeButton, cancelButton },
            DefaultButton = closeButton
        };

        closeAllButton.Click += static delegate { CloseOtherInstances(); };
        closeOthersButton.Click += static delegate { CloseOtherInstances(); };

        DialogHandler? dialogHandler = null;

        closeAllButton.Click += CopyToClipboardOnClose;
        closeButton.Click += CopyToClipboardOnClose;
        cancelButton.Click += CopyToClipboardOnClose;

        var previousForegroundWindow = IsStartedWithoutActivation() ? GetForegroundWindow() : IntPtr.Zero;

        // The handler is added after and removed before the task dialog one, keeping the subclass chain intact.
        page.Created += delegate
        {
            var handle = page.BoundDialog!.Handle;

            dialogHandler = new(handle);

            // The task dialog activates its window even when shown minimized, so the focus is given back once shown.
            if (previousForegroundWindow != IntPtr.Zero)
            {
                PostMessage(handle, WM_RESTORE_FOREGROUND, IntPtr.Zero, previousForegroundWindow);
            }

            if (icon is not null)
            {
                SendMessage(handle, WM_SETICON, 1, icon.Handle);
                SendMessage(handle, WM_SETICON, 0, icon.Handle);
            }
        };

        page.Destroyed += delegate { dialogHandler?.ReleaseHandle(); };

        TaskDialog.ShowDialog(page, TaskDialogStartupLocation.CenterScreen);

        // Copy only when the active window is closed, e.g., with Esc, not when it is closed by another instance.
        void CopyToClipboardOnClose(object? sender, EventArgs e)
        {
            var button = (TaskDialogButton)sender!;
            button.AllowCloseDialog = true;

            if (!page.Verification.Checked ||
                dialogHandler?.ClosedByOtherInstance == true ||
                GetForegroundWindow() != page.BoundDialog!.Handle)
            {
                return;
            }

            try
            {
                Clipboard.SetDataObject(text, copy: true, retryTimes: ClipboardRetryTimes, retryDelay: ClipboardRetryDelayMilliseconds);
            }
            catch (ExternalException)
            {
                button.AllowCloseDialog = false;
                page.Heading = "The clipboard is busy. Try closing again.";
            }
        }
    }

    private static void CloseOtherInstances()
    {
        using var current = Process.GetCurrentProcess();
        foreach (var process in Process.GetProcessesByName(current.ProcessName).Where(process => process.Id != current.Id))
        {
            using (process)
            {
                try
                {
                    var mainWindowHandle = process.MainWindowHandle;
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

    /// <summary>
    /// Returns a value indicating whether the app was started to be shown without activation, e.g., by Hourglass
    /// running the app silently, so the task dialog does not steal the focus.
    /// </summary>
    private static bool IsStartedWithoutActivation()
    {
        GetStartupInfo(out var startupInfo);

        return (startupInfo.dwFlags & STARTF_USESHOWWINDOW) != 0 &&
               startupInfo.wShowWindow is SW_SHOWNOACTIVATE or SW_SHOWMINNOACTIVE or SW_SHOWNA;
    }

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial IntPtr SendMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetForegroundWindow();

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string lpString);

    [LibraryImport("kernel32.dll", EntryPoint = "GetStartupInfoW")]
    private static partial void GetStartupInfo(out STARTUPINFO lpStartupInfo);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(IntPtr hWnd);

    [LibraryImport("user32.dll")]
    private static partial uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [LibraryImport("kernel32.dll")]
    private static partial uint GetCurrentThreadId();

    // The strings are pointers, as they point to the process memory that must not be freed by the marshaler.
    [StructLayout(LayoutKind.Sequential)]
    private struct STARTUPINFO
    {
        public int cb;
        public IntPtr lpReserved;
        public IntPtr lpDesktop;
        public IntPtr lpTitle;
        public int dwX;
        public int dwY;
        public int dwXSize;
        public int dwYSize;
        public int dwXCountChars;
        public int dwYCountChars;
        public int dwFillAttribute;
        public int dwFlags;
        public short wShowWindow;
        public short cbReserved2;
        public IntPtr lpReserved2;
        public IntPtr hStdInput;
        public IntPtr hStdOutput;
        public IntPtr hStdError;
    }

    /// <summary>
    /// Closes the task dialog like <c>WM_CLOSE</c> on the message posted by another instance and records it, and gives
    /// the focus back to the window posted with <see cref="WM_RESTORE_FOREGROUND"/> if the task dialog has it.
    /// </summary>
    private sealed class DialogHandler : NativeWindow
    {
        public DialogHandler(IntPtr handle) =>
            AssignHandle(handle);

        public bool ClosedByOtherInstance { get; private set; }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_RESTORE_FOREGROUND)
            {
                if (GetWindowThreadProcessId(GetForegroundWindow(), out _) == GetCurrentThreadId())
                {
                    SetForegroundWindow(m.LParam);
                }

                return;
            }

            if (m.Msg == WM_CLOSE_BY_OTHER_INSTANCE && WM_CLOSE_BY_OTHER_INSTANCE != 0)
            {
                ClosedByOtherInstance = true;
                m.Msg = WM_CLOSE;
            }

            base.WndProc(ref m);
        }
    }
}
