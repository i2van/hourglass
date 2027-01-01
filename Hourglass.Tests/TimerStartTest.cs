using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Hourglass.Parsing;
using Hourglass.Timing;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="TimerStart"/> class.
/// </summary>
public sealed class TimerStartTest
{
    #region TryGetLatestOccurrence

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetLatestOccurrence(DateTime,out DateTime)"/> returns <see langword="false"/> for a
    /// time span <see cref="TimerStart"/>.
    /// </summary>
    [Test]
    public async Task TryGetLatestOccurrenceWithTimeSpanReturnsFalse()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("2h")!;
        DateTime time = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetLatestOccurrence(time, out DateTime occurrence);

        // Assert
        await Assert.That(actual).IsFalse();
        await Assert.That(occurrence).IsEqualTo(DateTime.MinValue);
    }

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetLatestOccurrence(DateTime,out DateTime)"/> returns the most recent
    /// occurrence of a weekday that is not after the specified time.
    /// </summary>
    [Test]
    public async Task TryGetLatestOccurrenceWithWeekdayReturnsMostRecentOccurrence()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("Monday")!;
        DateTime time = new(2024, 3, 13, 10, 0, 0); // Wednesday

        // Act
        bool actual = timerStart.TryGetLatestOccurrence(time, out DateTime occurrence);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(occurrence.DayOfWeek).IsEqualTo(DayOfWeek.Monday);
        await Assert.That(occurrence <= time).IsTrue();
        await Assert.That(occurrence > time.AddDays(-7)).IsTrue();
    }

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetLatestOccurrence(DateTime,out DateTime)"/> returns the time itself when
    /// the specified time is an occurrence.
    /// </summary>
    [Test]
    public async Task TryGetLatestOccurrenceAtOccurrenceReturnsSameTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("Monday")!;
        DateTime time = new(2024, 3, 13, 10, 0, 0);
        await Assert.That(timerStart.TryGetLatestOccurrence(time, out DateTime occurrence)).IsTrue();

        // Act
        bool actual = timerStart.TryGetLatestOccurrence(occurrence, out DateTime sameOccurrence);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(sameOccurrence).IsEqualTo(occurrence);
    }

    #endregion

    #region TryGetStartTime

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetStartTime(DateTime,out DateTime)"/> returns the specified time minus the
    /// time span for a time span <see cref="TimerStart"/>.
    /// </summary>
    [Test]
    public async Task TryGetStartTimeWithTimeSpanReturnsTimeBefore()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("2h")!;
        DateTime now = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetStartTime(now, out DateTime start);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(start).IsEqualTo(new DateTime(2024, 3, 13, 8, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetStartTime(DateTime,out DateTime)"/> returns the end time of a timer
    /// started at the computed start time as the specified time for a time span <see cref="TimerStart"/>.
    /// </summary>
    [Test]
    public async Task TryGetStartTimeWithTimeSpanRoundTripsToEndTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("5h")!;
        DateTime now = new(2024, 3, 13, 10, 0, 0);
        await Assert.That(timerStart.TryGetStartTime(now, out DateTime start)).IsTrue();

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(now);
    }

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetStartTime(DateTime,out DateTime)"/> returns the latest occurrence for a
    /// date-time <see cref="TimerStart"/>.
    /// </summary>
    [Test]
    public async Task TryGetStartTimeWithWeekdayReturnsLatestOccurrence()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("Monday")!;
        DateTime now = new(2024, 3, 13, 10, 0, 0); // Wednesday

        // Act
        bool actual = timerStart.TryGetStartTime(now, out DateTime start);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(start.DayOfWeek).IsEqualTo(DayOfWeek.Monday);
        await Assert.That(start <= now).IsTrue();
    }

    /// <summary>
    /// Tests that <see cref="TimerStart.TryGetStartTime(DateTime,out DateTime)"/> resolves a date relative to the
    /// current date against the specified time, and fails if that occurrence is still in the future.
    /// </summary>
    [Test]
    [Arguments("today 3am", true)]
    [Arguments("today 3am + 2m", false)]
    [Arguments("today 4am", false)]
    [Arguments("today 2am + 30m", true)]
    public async Task TryGetStartTimeWithTodayResolvesAgainstSpecifiedTime(string input, bool expected)
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString(input)!;
        DateTime now = new(2024, 3, 13, 3, 1, 0);

        // Act
        bool actual = timerStart.TryGetStartTime(now, out DateTime start);

        // Assert
        await Assert.That(actual).IsEqualTo(expected);
        if (expected)
        {
            await Assert.That(start.Date).IsEqualTo(now.Date);
            await Assert.That(start <= now).IsTrue();
        }
    }

    #endregion

    #region Offset

    /// <summary>
    /// Tests that a time span <see cref="TimerStart"/> followed by a positive offset ends at the sum of both time spans.
    /// </summary>
    [Test]
    public async Task OffsetAddsToTimeSpan()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("5m+3m")!;
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(new DateTime(2024, 3, 13, 10, 8, 0));
    }

    /// <summary>
    /// Tests that a date-time <see cref="TimerStart"/> followed by a negative offset ends at the offset time before the
    /// date-time, and that its <see cref="TimerStart.Type"/> is <see cref="TimerStartType.DateTime"/>.
    /// </summary>
    [Test]
    public async Task OffsetSubtractsFromDateTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("until 10:00 - 5m")!;
        DateTime start = new(2024, 3, 13, 9, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(new DateTime(2024, 3, 13, 9, 55, 0));
        await Assert.That(timerStart.Type).IsEqualTo(TimerStartType.DateTime);
    }

    /// <summary>
    /// Tests that a date followed by an offset is parsed as the date with the offset applied, and that the original
    /// input, including the offset, is kept for the timer window editor.
    /// </summary>
    [Test]
    public async Task OffsetAppliesToDateInputAndKeepsOriginalInput()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("Oct 30 -10")!;
        DateTime start = new(2024, 10, 1, 9, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(new DateTime(2024, 10, 29, 23, 50, 0));
        await Assert.That(timerStart.OriginalInput).IsEqualTo("Oct 30 -10");
    }

    /// <summary>
    /// Tests that a fully specified date-time that has already passed, followed by an offset that moves the end time
    /// into the future, ends at the date-time with the offset applied.
    /// </summary>
    [Test]
    [Arguments("2024-03-13T10:00:00 + 5m")]
    [Arguments("2024-03-13T10:00:00 + 3m + 2m")]
    public async Task OffsetAppliesToPastFullDateTime(string input)
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString(input)!;
        DateTime start = new(2024, 3, 13, 10, 2, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(new DateTime(2024, 3, 13, 10, 5, 0));
    }

    /// <summary>
    /// Tests that a UTC date-time that has just passed, followed by an offset, ends at the offset time after it.
    /// </summary>
    [Test]
    public async Task OffsetAppliesToPastUtcDateTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("2024-03-13T10:00:00Z + 2m")!;
        DateTime utcDateTime = new(2024, 3, 13, 10, 0, 0, DateTimeKind.Utc);
        DateTime start = utcDateTime.AddSeconds(1).ToLocalTime();

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(utcDateTime.AddMinutes(2).ToLocalTime());
    }

    /// <summary>
    /// Tests that a fully specified date-time followed by an offset fails to compute an end time if the end time with
    /// the offset applied, or the result of any step of an offset chain, has already passed.
    /// </summary>
    [Test]
    [Arguments("2024-03-13T10:00:00 + 1m")]
    [Arguments("2024-03-13T10:00:00 - 1m + 6m")]
    public async Task OffsetToPastFullDateTimeFailsToGetEndTimeIfStillPast(string input)
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString(input)!;
        DateTime start = new(2024, 3, 13, 10, 2, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out _);

        // Assert
        await Assert.That(actual).IsFalse();
    }

    /// <summary>
    /// Tests that a leading <c>+</c> is parsed as the time span without the sign.
    /// </summary>
    [Test]
    public async Task LeadingPlusIsParsedAsTimeSpan()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("+3m")!;
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(start.AddMinutes(3));
        await Assert.That(timerStart.Type).IsEqualTo(TimerStartType.TimeSpan);
    }

    /// <summary>
    /// Tests that a leading <c>-</c> is not a valid timer start on its own.
    /// </summary>
    [Test]
    public async Task LeadingMinusIsInvalid()
    {
        await Assert.That(TimerStart.FromString("-3m")).IsNull();
    }

    /// <summary>
    /// Tests that chained offsets are applied from left to right.
    /// </summary>
    [Test]
    [Arguments("5m+3m+1m")]
    [Arguments("5+3m +1m")]
    public async Task ChainedOffsetsAreAppliedLeftToRight(string input)
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString(input)!;
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out DateTime end);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(end).IsEqualTo(start.AddMinutes(9));
        await Assert.That(timerStart.Type).IsEqualTo(TimerStartType.TimeSpan);
    }

    /// <summary>
    /// Tests that the start time of a timer with chained offsets is recovered from its end time.
    /// </summary>
    [Test]
    public async Task ChainedOffsetsStartTimeIsRecoveredFromEndTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("5m+3m-1m")!;
        DateTime start = new(2024, 3, 13, 10, 0, 0);
        DateTime end = start.AddMinutes(7);

        // Act
        bool actual = timerStart.TryGetStartTime(end, out DateTime recoveredStart);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(recoveredStart).IsEqualTo(start);
    }

    /// <summary>
    /// Tests that a negative offset that would end the timer before it starts fails to compute an end time.
    /// </summary>
    [Test]
    public async Task NegativeOffsetBeyondTimeSpanFailsToGetEndTime()
    {
        // Arrange
        TimerStart timerStart = TimerStart.FromString("5m-10m")!;
        DateTime start = new(2024, 3, 13, 10, 0, 0);

        // Act
        bool actual = timerStart.TryGetEndTime(start, out _);

        // Assert
        await Assert.That(actual).IsFalse();
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.TryParseLeadingOffsets"/> splits a chain of signed time spans, and rejects
    /// input that is not a chain of time spans.
    /// </summary>
    [Test]
    public async Task TryParseLeadingOffsetsSplitsSignedTimeSpanChain()
    {
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m-1m", out IReadOnlyList<Offset> offsets)).IsTrue();
        await Assert.That(offsets.Count).IsEqualTo(2);
        await Assert.That(offsets[0] is NegativeOffset).IsFalse();
        await Assert.That(offsets[1] is NegativeOffset).IsTrue();

        await Assert.That(TimerStartToken.TryParseLeadingOffsets("3m", out _)).IsFalse();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+until 10:00", out _)).IsFalse();
    }

    #endregion
}
