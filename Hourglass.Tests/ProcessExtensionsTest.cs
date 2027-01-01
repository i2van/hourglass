using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

using Hourglass.Extensions;

using TUnit.Assertions.Enums;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="ProcessExtensions"/> class.
/// </summary>
public sealed partial class ProcessExtensionsTest
{
    /// <summary>
    /// Tests that <see cref="ProcessExtensions.QuoteArgument"/> returns the argument that is parsed back as is by the
    /// <c>CommandLineToArgvW</c>.
    /// </summary>
    /// <param name="argument">The argument.</param>
    [Test]
    [Arguments("")]
    [Arguments("a b")]
    [Arguments("a\"b")]
    [Arguments("a\\\"b")]
    [Arguments("a\\b\\")]
    [Arguments("a\\\\")]
    [Arguments("\\\\\"")]
    [Arguments("\"\"")]
    [Arguments("{\"Title\":\"T \\\"q\\\" \\\\\",\"Iteration\":1}")]
    public async Task QuoteArgumentRoundTrips(string argument)
    {
        // Act
        string[] actual = CommandLineToArgs($"app.exe {ProcessExtensions.QuoteArgument(argument)}");

        // Assert
        await Assert.That(actual).IsEquivalentTo(new[] { "app.exe", argument }, CollectionOrdering.Matching);
    }

    /// <summary>
    /// Splits the command line into the arguments as the <c>CommandLineToArgvW</c> does.
    /// </summary>
    /// <param name="commandLine">The command line.</param>
    /// <returns>The arguments.</returns>
    internal static string[] CommandLineToArgs(string commandLine)
    {
        IntPtr argv = CommandLineToArgv(commandLine, out int argc);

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

    [LibraryImport("shell32.dll", EntryPoint = "CommandLineToArgvW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr CommandLineToArgv(string lpCmdLine, out int pNumArgs);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr LocalFree(IntPtr hMem);
}
