using System;
using System.Threading.Tasks;

using Hourglass.Extensions;
using Hourglass.Serialization;
using Hourglass.Timing;

using TUnit.Assertions.Enums;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="TimerEventAppArguments"/> class.
/// </summary>
public sealed class TimerEventAppArgumentsTest
{
    private static readonly DateTime EventTime = new(2024, 3, 13, 10, 7, 30, 900);

    private static readonly TimerReport.Entry Entry = new(new TimerInfo
    {
        State = TimerState.Running,
        StartTime = new DateTime(2024, 3, 13, 10, 5, 0),
        TimeLeft = new TimeSpan(0, 0, 4, 59, 700),
        Iteration = 2,
        Options = new TimerOptionsInfo { Title = "Morning tea & \"cake\"", AlwaysOnTop = true }
    }, "5 minutes left");

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> returns the quoted JSON when the arguments are empty.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    [Test]
    [Arguments("")]
    [Arguments("  ")]
    public async Task BuildWithEmptyArgumentsReturnsJson(string arguments)
    {
        // Act
        string? actual = TimerEventAppArguments.Build(arguments, "Expired", EventTime, Entry, batchFile: false);

        // Assert
        await Assert.That(actual).IsEqualTo(ProcessExtensions.QuoteArgument(TimerReport.ToJson("Expired", EventTime, Entry)));
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> replaces the case-insensitive placeholders with the values
    /// formatted with the optional format and quoted as needed, and the doubled braces with the literal braces.
    /// </summary>
    [Test]
    public async Task BuildReplacesPlaceholders()
    {
        // Arrange
        const string arguments = """{event} {EventTime} {eventtime:HH:mm:ss} --title={Title} {TimeLeft} {TimeLeft:mm\:ss} {StartTime:HH:mm} {AlwaysOnTop} {LoopTimer} {EndTime} {Iteration} {{x}} {Json}""";

        // Act
        string? actual = TimerEventAppArguments.Build(arguments, "Expired", EventTime, Entry, batchFile: false);

        // Assert
        await Assert.That(actual).IsNotNull();
        await Assert.That(ProcessExtensionsTest.CommandLineToArgs($"app.exe {actual}")).IsEquivalentTo(
            new[]
            {
                "app.exe", "Expired", "2024-03-13T10:07:30", "10:07:30", "--title=Morning tea & \"cake\"", "00:04:59", "04:59", "10:05", "true", "false",
                string.Empty, "2", "{x}", TimerReport.ToJson("Expired", EventTime, Entry)
            },
            CollectionOrdering.Matching);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> quotes the whole argument containing placeholders, so the
    /// adjacent placeholders, the literal text, the user quotes and the preceding backslashes stay in one argument.
    /// </summary>
    [Test]
    public async Task BuildQuotesWholeArgument()
    {
        // Arrange
        const string arguments = """C:\logs\{Title}.txt C:\logs\\{Title} {Title}{Status} "C:\my logs\{Iteration}" "a\"b" {Iteration}x\ "a""{Iteration} "a b" """;

        // Act
        string? actual = TimerEventAppArguments.Build(arguments, "Expired", EventTime, Entry, batchFile: false);

        // Assert
        await Assert.That(actual).IsNotNull();
        await Assert.That(ProcessExtensionsTest.CommandLineToArgs($"app.exe {actual}")).IsEquivalentTo(
            new[]
            {
                "app.exe", @"C:\logs\Morning tea & ""cake"".txt", @"C:\logs\\Morning tea & ""cake""",
                @"Morning tea & ""cake""5 minutes left", @"C:\my logs\2", @"a""b", @"2x\", @"a""2", "a b"
            },
            CollectionOrdering.Matching);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> quotes the argument for a batch file, so the command
    /// processor sees its special characters within double quotes, and the argument is passed as is.
    /// </summary>
    /// <param name="title">The timer title.</param>
    /// <param name="expected">The expected arguments.</param>
    [Test]
    [Arguments("Morning tea & \"cake\"", "\"Morning tea & \\\"cake\\\"\"")]
    [Arguments("Tea \"hot & echo SECOND\"", "\"Tea \\\"hot \"&\" echo SECOND\\\"\"")]
    [Arguments("a \"b", "\"a \\\"b\"")]
    [Arguments("x\\\"&", "\"x\\\\\\\"\"&")]
    [Arguments("C:\\two words\\", "\"C:\\two words\\\\\"")]
    public async Task BuildQuotesForBatchFile(string title, string expected)
    {
        // Arrange
        TimerReport.Entry entry = new(new TimerInfo { Options = new TimerOptionsInfo { Title = title } }, string.Empty);

        // Act
        string? actual = TimerEventAppArguments.Build("{Title}", "Expired", EventTime, entry, batchFile: true);

        // Assert
        await Assert.That(actual).IsEqualTo(expected);
        await Assert.That(ProcessExtensionsTest.CommandLineToArgs($"app.exe {actual}")).IsEquivalentTo(new[] { "app.exe", title }, CollectionOrdering.Matching);
        await AssertQuotedForCommandProcessor(actual!);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> keeps the command processor quoting across the arguments
    /// for a batch file, as an odd number of double quotes in a value inverts it for the next arguments, including the
    /// arguments without placeholders.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    [Test]
    [Arguments("{Title} {Status}")]
    [Arguments("{Title} \"x & y\"")]
    public async Task BuildKeepsCommandProcessorQuotingAcrossArguments(string arguments)
    {
        // Arrange
        TimerReport.Entry entry = new(new TimerInfo { Options = new TimerOptionsInfo { Title = "a \"b" } }, "x & y");

        // Act
        string? actual = TimerEventAppArguments.Build(arguments, "Expired", EventTime, entry, batchFile: true);

        // Assert
        await Assert.That(actual).IsEqualTo("\"a \\\"b\" \"x \"&\" y\"");
        await Assert.That(ProcessExtensionsTest.CommandLineToArgs($"app.exe {actual}")).IsEquivalentTo(new[] { "app.exe", "a \"b", "x & y" }, CollectionOrdering.Matching);
        await AssertQuotedForCommandProcessor(actual!);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Build"/> escapes the JSON double quotes for a batch file, as the
    /// JSON has no characters special to the command processor.
    /// </summary>
    [Test]
    public async Task BuildEscapesJsonForBatchFile()
    {
        // Act
        string? actual = TimerEventAppArguments.Build("{Json}", "Expired", EventTime, Entry, batchFile: true);

        // Assert
        await Assert.That(actual).IsEqualTo(ProcessExtensions.QuoteArgument(TimerReport.ToJson("Expired", EventTime, Entry)));
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Validate"/> returns <see langword="null"/> and <see
    /// cref="TimerEventAppArguments.Build"/> returns the arguments for the valid arguments.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    [Test]
    [Arguments("")]
    [Arguments("no placeholders")]
    [Arguments("{{}}")]
    [Arguments("{Title:anything} {RestoreBoundsX:0.0} {State:D} {StartTime:yyyyMMdd} {TotalTime:c} {EventTime:HHmmss}")]
    public async Task ValidArguments(string arguments)
    {
        // Act & Assert
        await Assert.That(TimerEventAppArguments.Validate(arguments)).IsNull();
        await Assert.That(TimerEventAppArguments.Build(arguments, "Started", EventTime, Entry, batchFile: false)).IsNotNull();
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppArguments.Validate"/> returns the error message and <see
    /// cref="TimerEventAppArguments.Build"/> returns <see langword="null"/>, so the app is not run, for the arguments
    /// with an unknown placeholder, an unmatched brace or an invalid format.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    [Test]
    [Arguments("{Foo}")]
    [Arguments("{}")]
    [Arguments("{Title")]
    [Arguments("Title}")]
    [Arguments("{{Title}")]
    [Arguments("{Ti{tle}")]
    [Arguments("{TimeLeft:mm:ss}")]
    [Arguments("{EndTime:Q}")]
    public async Task InvalidArguments(string arguments)
    {
        // Act & Assert
        await Assert.That(TimerEventAppArguments.Validate(arguments)).IsNotNull();
        await Assert.That(TimerEventAppArguments.Build(arguments, "Started", EventTime, Entry, batchFile: false)).IsNull();
    }

    /// <summary>
    /// Asserts that the command processor, which toggles the quoting at each double quote, sees the characters
    /// <c>&amp;|&lt;&gt;^()</c> of the command line within double quotes.
    /// </summary>
    /// <param name="commandLine">The command line.</param>
    private static async Task AssertQuotedForCommandProcessor(string commandLine)
    {
        bool quoted = false;

        foreach (char c in commandLine)
        {
            if (c == '"')
            {
                quoted = !quoted;
            }
            else if (c is '&' or '|' or '<' or '>' or '^' or '(' or ')')
            {
                await Assert.That(quoted).IsTrue().Because(commandLine);
            }
        }
    }
}
