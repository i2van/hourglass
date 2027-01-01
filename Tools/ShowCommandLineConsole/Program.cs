using System;
using System.Runtime.InteropServices;
using System.Text;

namespace ShowCommandLine;

/// <summary>
/// Writes the raw command line and the arguments as parsed by <c>CommandLineToArgvW</c> to the console.
/// Use it as the console app run on timer events to check the arguments that Hourglass passes.
/// </summary>
internal static partial class Program
{
    private static void Main()
    {
        // The console may be shared, e.g., with a command prompt, so restore its encoding on exit.
        var outputEncoding = Console.OutputEncoding;
        Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        try
        {
            Console.WriteLine(CommandLineText.Get());

            // Keep the console window open if it was created for the app, e.g., when it is run by Hourglass, but not
            // when it has no window, e.g., when it is run silently, or is shared, e.g., when it is run from a command
            // prompt.
            if (GetConsoleWindow() != IntPtr.Zero && GetConsoleProcessList(new uint[1], 1) == 1 && !Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.Write("Press any key to close...");
                Console.ReadKey(intercept: true);
            }
        }
        finally
        {
            Console.OutputEncoding = outputEncoding;
        }
    }

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GetConsoleWindow();

    [LibraryImport("kernel32.dll")]
    private static partial uint GetConsoleProcessList([Out] uint[] processList, uint processCount);
}
