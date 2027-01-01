using System;
using System.Linq;
using System.Threading.Tasks;

using Hourglass.Timing;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="CommandLineArguments"/> class.
/// </summary>
public sealed class CommandLineArgumentsTest
{
    /// <summary>
    /// Tests that <c>--start-time</c> is kept alongside every timer specified with <c>--multi-timers</c>.
    /// </summary>
    [Test]
    public async Task ParseStartTimeWithMultiTimersKeepsStartTimeAndAllTimers()
    {
        // Arrange
        string[] args = ["--multi-timers", "on", "-ss", "2h", "1h", "3h", "5h"];
        DateTime now = DateTime.Now;

        // Act
        CommandLineArguments arguments = CommandLineArguments.Parse(args);

        // Assert
        await Assert.That(arguments.HasParseError).IsFalse().Because(arguments.ParseErrorMessage!);
        await Assert.That(arguments.StartTime).IsNotNull();
        await Assert.That(arguments.StartTime.TryGetStartTime(now, out DateTime start)).IsTrue();
        await Assert.That(start).IsEqualTo(now.AddHours(-2));
        await Assert.That(arguments.TimerStart.Count()).IsEqualTo(3);
    }

    /// <summary>
    /// Tests that a timer input followed by a negative offset is parsed as a single timer with the offset applied.
    /// </summary>
    [Test]
    public async Task ParseTimerStartWithNegativeOffsetAppliesOffset()
    {
        // Arrange
        string[] args = ["5m", "-3m"];
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        CommandLineArguments arguments = CommandLineArguments.Parse(args);

        // Assert
        await Assert.That(arguments.HasParseError).IsFalse().Because(arguments.ParseErrorMessage!);
        await Assert.That(arguments.TimerStart.Count()).IsEqualTo(1);
        await Assert.That(arguments.TimerStart.Single().TryGetEndTime(start, out DateTime end)).IsTrue();
        await Assert.That(end).IsEqualTo(start.AddMinutes(2));
    }

    /// <summary>
    /// Tests that a trailing offset is applied to every timer specified with <c>--multi-timers</c>.
    /// </summary>
    [Test]
    public async Task ParseMultiTimersWithTrailingOffsetAppliesOffsetToEachTimer()
    {
        // Arrange
        string[] args = ["--multi-timers", "on", "5m", "10m", "+3m"];
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        CommandLineArguments arguments = CommandLineArguments.Parse(args);

        // Assert
        await Assert.That(arguments.HasParseError).IsFalse().Because(arguments.ParseErrorMessage!);
        TimerStart[] timerStarts = arguments.TimerStart.ToArray();
        await Assert.That(timerStarts.Length).IsEqualTo(2);
        await Assert.That(timerStarts[0].TryGetEndTime(start, out DateTime end1)).IsTrue();
        await Assert.That(end1).IsEqualTo(start.AddMinutes(8));
        await Assert.That(timerStarts[1].TryGetEndTime(start, out DateTime end2)).IsTrue();
        await Assert.That(end2).IsEqualTo(start.AddMinutes(13));
    }

    /// <summary>
    /// Tests that a trailing offset parameter containing several offsets, quoted as one argument, is applied to every timer
    /// specified with <c>--multi-timers</c>.
    /// </summary>
    [Test]
    public async Task ParseMultiTimersWithQuotedChainedTrailingOffsetAppliesAllOffsetsToEachTimer()
    {
        // Arrange
        string[] args = ["--multi-timers", "on", "5m", "10m", "+3m -1m"];
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        CommandLineArguments arguments = CommandLineArguments.Parse(args);

        // Assert
        await Assert.That(arguments.HasParseError).IsFalse().Because(arguments.ParseErrorMessage!);
        TimerStart[] timerStarts = arguments.TimerStart.ToArray();
        await Assert.That(timerStarts.Length).IsEqualTo(2);
        await Assert.That(timerStarts[0].TryGetEndTime(start, out DateTime end1)).IsTrue();
        await Assert.That(end1).IsEqualTo(start.AddMinutes(7));
        await Assert.That(timerStarts[1].TryGetEndTime(start, out DateTime end2)).IsTrue();
        await Assert.That(end2).IsEqualTo(start.AddMinutes(12));
    }

    /// <summary>
    /// Tests that a trailing offset is added to a timer that already has an offset specified with <c>--multi-timers</c>.
    /// </summary>
    [Test]
    public async Task ParseMultiTimersWithTrailingOffsetChainsWithTimerOffset()
    {
        // Arrange
        string[] args = ["--multi-timers", "on", "5m+1m", "10m", "+3m"];
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        CommandLineArguments arguments = CommandLineArguments.Parse(args);

        // Assert
        await Assert.That(arguments.HasParseError).IsFalse().Because(arguments.ParseErrorMessage!);
        TimerStart[] timerStarts = arguments.TimerStart.ToArray();
        await Assert.That(timerStarts.Length).IsEqualTo(2);
        await Assert.That(timerStarts[0].TryGetEndTime(start, out DateTime end1)).IsTrue();
        await Assert.That(end1).IsEqualTo(start.AddMinutes(9));
        await Assert.That(timerStarts[1].TryGetEndTime(start, out DateTime end2)).IsTrue();
        await Assert.That(end2).IsEqualTo(start.AddMinutes(13));
    }
}
