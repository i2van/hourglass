using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;

namespace ShowCommandLine;

/// <summary>
/// Formats the raw command line and the arguments as parsed by <c>CommandLineToArgvW</c>. Shared by the
/// <c>ShowCommandLine</c> and <c>ShowCommandLineConsole</c> apps.
/// </summary>
internal static partial class CommandLineText
{
    /// <summary>
    /// Returns the raw command line of the current process followed by each argument in brackets, so leading and
    /// trailing spaces are visible.
    /// </summary>
    /// <returns>The command line and the arguments text.</returns>
    public static string Get()
    {
        var commandLine = Marshal.PtrToStringUni(GetCommandLineW())!;
        var arguments = CommandLineToArgs(commandLine, out var error)?.Skip(1).ToArray();
        var argumentsHeader = arguments is null ? "Arguments" : $"Arguments ({arguments.Length})";
        var argumentLines = arguments is null
            ? $"Error: {error}"
            : arguments.Length == 0
                ? "(none)"
                : string.Join(Environment.NewLine, arguments.Select(static (argument, index) => $"{index + 1}: [{argument}]"));

        return $"""
            Command line

            {commandLine}

            {argumentsHeader}

            {argumentLines}
            """;
    }

    private static string[]? CommandLineToArgs(string commandLine, out string? error)
    {
        var argv = CommandLineToArgvW(commandLine, out var argc);
        if (argv == IntPtr.Zero)
        {
            error = new Win32Exception().Message;
            return null;
        }

        error = null;

        try
        {
            var args = new string[argc];
            for (var i = 0; i < argc; i++)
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

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GetCommandLineW();

    [LibraryImport("shell32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr CommandLineToArgvW(string lpCmdLine, out int pNumArgs);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr LocalFree(IntPtr hMem);
}
