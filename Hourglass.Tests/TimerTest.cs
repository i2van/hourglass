using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Parsing;
using Hourglass.Serialization;
using Hourglass.Timing;

using TUnit.Assertions.Enums;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="Timer"/> class.
/// </summary>
public sealed class TimerTest
{
    [Test]
    [Arguments(TimerState.Running)]
    [Arguments(TimerState.Paused)]
    [Arguments(TimerState.Expired)]
    public async Task RestartRaisesOnlyRestartedWithNewTimerState(TimerState initialState)
    {
        using Timer timer = new(new TimerOptions());
        TimerStart? startTime = initialState == TimerState.Expired ? TimerStart.FromString("2h") : null;
        await Assert.That(timer.Start(TimerStart.FromString("1h")!, initialState == TimerState.Paused, startTime)).IsTrue();
        await Assert.That(timer.State).IsEqualTo(initialState);

        List<string> events = [];
        TimerInfo? restartedInfo = null;
        timer.Started += delegate { events.Add(nameof(TimerBase.Started)); };
        timer.Stopped += delegate { events.Add(nameof(TimerBase.Stopped)); };
        timer.Paused += delegate { events.Add(nameof(TimerBase.Paused)); };
        timer.Resumed += delegate { events.Add(nameof(TimerBase.Resumed)); };
        timer.Expired += delegate { events.Add(nameof(TimerBase.Expired)); };
        timer.Restarted += delegate
        {
            events.Add(nameof(TimerBase.Restarted));
            restartedInfo = timer.ToTimerInfo();
        };

        timer.Restart();

        await Assert.That(events).IsEquivalentTo(new[] { nameof(TimerBase.Restarted) }, CollectionOrdering.Matching);
        await Assert.That(restartedInfo).IsNotNull();
        await Assert.That(restartedInfo.State).IsEqualTo(TimerState.Running);
        await Assert.That(restartedInfo.Iteration).IsEqualTo(2u);
        await Assert.That(restartedInfo.TotalTime).IsEqualTo(TimeSpan.FromHours(1));
        await Assert.That(restartedInfo.EndTime - restartedInfo.StartTime).IsEqualTo(restartedInfo.TotalTime);
        await Assert.That(restartedInfo.TimerStart?.TimerStartToken?.OriginalInput).IsEqualTo("1h");

        timer.Stop();

        await Assert.That(events).IsEquivalentTo(new[] { nameof(TimerBase.Restarted), nameof(TimerBase.Stopped) }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RestartWithImmediateExpiryRaisesRestartedThenExpired()
    {
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.Zero)).IsTrue();

        List<string> events = [];
        TimerState? restartedState = null;
        timer.Started += delegate { events.Add(nameof(TimerBase.Started)); };
        timer.Stopped += delegate { events.Add(nameof(TimerBase.Stopped)); };
        timer.Expired += delegate { events.Add(nameof(TimerBase.Expired)); };
        timer.Restarted += delegate
        {
            events.Add(nameof(TimerBase.Restarted));
            restartedState = timer.State;
        };

        timer.Restart();

        await Assert.That(events).IsEquivalentTo(new[] { nameof(TimerBase.Restarted), nameof(TimerBase.Expired) }, CollectionOrdering.Matching);
        await Assert.That(restartedState).IsEqualTo(TimerState.Running);
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
    }

    /// <summary>
    /// Tests that starting a timer at an explicit start time whose end is already past marks the timer as expired.
    /// </summary>
    [Test]
    public async Task StartWithExplicitStartAfterEndMarksTimerExpired()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart timerStart = TimerStart.FromString("1h")!;
        TimerStart startTime = TimerStart.FromString("2h")!;

        // Act
        bool actual = timer.Start(timerStart, false, startTime);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
        await Assert.That(timer.TimeLeft).IsEqualTo(TimeSpan.Zero);
    }

    /// <summary>
    /// Tests that starting a timer at an explicit start time whose end is in the future leaves the timer running with the
    /// remaining time.
    /// </summary>
    [Test]
    public async Task StartWithExplicitStartBeforeEndLeavesTimerRunning()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart timerStart = TimerStart.FromString("5h")!;
        TimerStart startTime = TimerStart.FromString("2h")!;

        // Act
        bool actual = timer.Start(timerStart, false, startTime);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
        await Assert.That(timer.TimeLeft > TimeSpan.FromHours(2.9)).IsTrue();
        await Assert.That(timer.TimeLeft <= TimeSpan.FromHours(3)).IsTrue();
    }

    /// <summary>
    /// Tests that the Started event of a timer started at an explicit start time in the past sees the elapsed and
    /// remaining time counted from that start time.
    /// </summary>
    [Test]
    public async Task StartWithExplicitStartRaisesStartedWithCurrentTimes()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimeSpan? startedTimeElapsed = null;
        TimeSpan? startedTimeLeft = null;
        timer.Started += delegate
        {
            startedTimeElapsed = timer.TimeElapsed;
            startedTimeLeft = timer.TimeLeft;
        };

        // Act
        bool actual = timer.Start(TimerStart.FromString("5h")!, false, TimerStart.FromString("2h")!);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(startedTimeElapsed >= TimeSpan.FromHours(2)).IsTrue();
        await Assert.That(startedTimeElapsed < TimeSpan.FromHours(2.1)).IsTrue();
        await Assert.That(startedTimeLeft > TimeSpan.FromHours(2.9)).IsTrue();
        await Assert.That(startedTimeLeft <= TimeSpan.FromHours(3)).IsTrue();
    }

    /// <summary>
    /// Tests that the timer events carry the time the timer state was computed for, so the event time is consistent
    /// with the time left.
    /// </summary>
    [Test]
    public async Task TimerEventsCarryEventTimeOfTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        List<(string Name, DateTime EventTime, DateTime? EndTime, TimeSpan? TimeLeft)> events = [];
        timer.Started += (_, e) => events.Add((nameof(TimerBase.Started), e.EventTime, timer.EndTime, timer.TimeLeft));
        timer.Paused += (_, e) => events.Add((nameof(TimerBase.Paused), e.EventTime, null, null));
        timer.Resumed += (_, e) => events.Add((nameof(TimerBase.Resumed), e.EventTime, timer.EndTime, timer.TimeLeft));
        timer.Stopped += (_, e) => events.Add((nameof(TimerBase.Stopped), e.EventTime, null, null));
        DateTime before = DateTime.Now;

        // Act
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        timer.Pause();
        timer.Resume();
        timer.Stop();

        // Assert
        DateTime after = DateTime.Now;
        await Assert.That(events.ConvertAll(static e => e.Name)).IsEquivalentTo(
            new[] { nameof(TimerBase.Started), nameof(TimerBase.Paused), nameof(TimerBase.Resumed), nameof(TimerBase.Stopped) },
            CollectionOrdering.Matching);

        foreach ((string _, DateTime eventTime, DateTime? endTime, TimeSpan? timeLeft) in events)
        {
            await Assert.That(eventTime >= before && eventTime <= after).IsTrue();

            if (endTime is not null)
            {
                await Assert.That(timeLeft).IsEqualTo(endTime - eventTime);
            }
        }
    }

    /// <summary>
    /// Tests that the Stopped event carries the timer state before the stop, so a reset expired timer is distinguished
    /// from a stopped running or paused timer.
    /// </summary>
    [Test]
    [Arguments(TimerState.Running)]
    [Arguments(TimerState.Paused)]
    [Arguments(TimerState.Expired)]
    public async Task StoppedEventCarriesPreviousState(TimerState initialState)
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart? startTime = initialState == TimerState.Expired ? TimerStart.FromString("2h") : null;
        await Assert.That(timer.Start(TimerStart.FromString("1h")!, initialState == TimerState.Paused, startTime)).IsTrue();
        await Assert.That(timer.State).IsEqualTo(initialState);

        TimerState? previousState = null;
        timer.Stopped += (_, e) => previousState = e.PreviousState;

        // Act
        timer.Stop();

        // Assert
        await Assert.That(previousState).IsEqualTo(initialState);
    }

    /// <summary>
    /// Tests that the Restarted event carries the time the timer state was computed for.
    /// </summary>
    [Test]
    public async Task RestartedEventCarriesEventTimeOfTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        (DateTime EventTime, DateTime? EndTime, TimeSpan? TimeLeft)? restarted = null;
        timer.Restarted += (_, e) => restarted = (e.EventTime, timer.EndTime, timer.TimeLeft);
        DateTime before = DateTime.Now;

        // Act
        timer.Restart();

        // Assert
        DateTime after = DateTime.Now;
        await Assert.That(restarted).IsNotNull();
        await Assert.That(restarted.Value.EventTime >= before && restarted.Value.EventTime <= after).IsTrue();
        await Assert.That(restarted.Value.TimeLeft).IsEqualTo(restarted.Value.EndTime - restarted.Value.EventTime);
    }

    /// <summary>
    /// Tests that <see cref="TimerBase.Update"/> returns the time the refreshed timer state is computed for, so the
    /// event raised for a timer replaced rather than stopped carries the current timer data.
    /// </summary>
    [Test]
    public async Task UpdateReturnsTimeOfRefreshedTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        System.Threading.Thread.Sleep(50);

        // Act
        DateTime now = timer.Update();

        // Assert
        await Assert.That(timer.TimeLeft).IsEqualTo(timer.EndTime - now);
        await Assert.That(timer.TimeElapsed).IsEqualTo(now - timer.StartTime);
    }

    /// <summary>
    /// Tests that <see cref="TimerBase.Update"/> returns the time the looped timer state is computed for, even if an
    /// Expired event handler delays the loop.
    /// </summary>
    [Test]
    public async Task UpdateReturnsTimeOfLoopedTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { LoopTimer = true });
        await Assert.That(timer.Start(TimerStart.FromString("1s")!)).IsTrue();
        System.Threading.Thread.Sleep(1100);
        timer.Expired += static delegate { System.Threading.Thread.Sleep(200); };

        // Act
        DateTime now = timer.Update();

        // Assert
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
        await Assert.That(timer.Iteration).IsEqualTo(2u);
        await Assert.That(now >= timer.StartTime).IsTrue();
        await Assert.That(timer.TimeLeft).IsEqualTo(timer.EndTime - now);
    }

    /// <summary>
    /// Tests that the Expired event carries the expiry time, even if an earlier event handler delays the later ones.
    /// </summary>
    [Test]
    public async Task ExpiredEventCarriesExpiryTimeDespiteDelayingHandler()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        DateTime? delayedUntil = null;
        DateTime? eventTime = null;
        DateTime? endTime = null;
        timer.Expired += delegate
        {
            System.Threading.Thread.Sleep(100);
            delayedUntil = DateTime.Now;
        };
        timer.Expired += (_, e) =>
        {
            eventTime = e.EventTime;
            endTime = timer.EndTime;
        };
        DateTime before = DateTime.Now;

        // Act
        await Assert.That(timer.Start(TimerStart.Zero)).IsTrue();

        // Assert
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
        await Assert.That(eventTime).IsNotNull();
        await Assert.That(delayedUntil).IsNotNull();
        await Assert.That(eventTime >= before).IsTrue();
        await Assert.That(eventTime >= endTime).IsTrue();
        await Assert.That(eventTime < delayedUntil).IsTrue();
    }

    /// <summary>
    /// Tests that the Resumed event of a date-time timer sees the fixed end time rather than one shifted by the pause.
    /// </summary>
    [Test]
    public async Task ResumeDateTimeTimerRaisesResumedWithFixedEndTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        string deadline = DateTime.Now.AddHours(2).ToString("HH:mm", CultureInfo.InvariantCulture);
        await Assert.That(timer.Start(TimerStart.FromString($"until {deadline}")!)).IsTrue();
        DateTime? fixedEnd = timer.EndTime;
        timer.Pause();
        System.Threading.Thread.Sleep(50);

        DateTime? resumedEndTime = null;
        TimeSpan? resumedTotalTime = null;
        DateTime? resumedStartTime = null;
        TimeSpan? resumedTimeLeft = null;
        timer.Resumed += delegate
        {
            resumedEndTime = timer.EndTime;
            resumedTotalTime = timer.TotalTime;
            resumedStartTime = timer.StartTime;
            resumedTimeLeft = timer.TimeLeft;
        };
        DateTime beforeResume = DateTime.Now;

        // Act
        timer.Resume();

        // Assert
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
        await Assert.That(resumedEndTime).IsEqualTo(fixedEnd);
        await Assert.That(timer.EndTime).IsEqualTo(fixedEnd);
        await Assert.That(resumedTotalTime).IsEqualTo(resumedEndTime - resumedStartTime);
        await Assert.That(resumedTimeLeft <= fixedEnd - beforeResume).IsTrue();
    }

    /// <summary>
    /// Tests that adjusting a running timer by a positive offset adds the offset to the time left.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerWithPositiveOffsetAddsTimeLeft()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
        await Assert.That(timer.TimeLeft > TimeSpan.FromMinutes(62.9)).IsTrue();
        await Assert.That(timer.TimeLeft <= TimeSpan.FromMinutes(63)).IsTrue();
    }

    /// <summary>
    /// Tests that a chain of offsets on a running timer is applied in order, so <c>+3m-1m</c> adds a net 2 minutes.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerWithChainedOffsetsAppliesAllOffsets()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m-1m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "+3m-1m");
        await Assert.That(timer.TimeLeft <= TimeSpan.FromMinutes(62)).IsTrue();
    }

    /// <summary>
    /// Tests that a chain of offsets is rejected as a whole when its result would leave no time left, so the timer is unchanged.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerWithChainedOffsetsLeavingNoTimeLeftLeavesTimerUnchanged()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1m")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+1m-5m", out IReadOnlyList<Offset> offsets)).IsTrue();
        TimeSpan before = timer.TimeLeft!.Value;

        // Act
        bool actual = timer.Adjust(offsets, "+1m-5m");
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
        await Assert.That(timer.TimeLeft <= before).IsTrue();
        await Assert.That(timer.TimeLeft > before - TimeSpan.FromSeconds(1)).IsTrue();
    }

    /// <summary>
    /// Tests that adjusting a running timer by a negative offset subtracts the offset from the time left.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerWithNegativeOffsetSubtractsTimeLeft()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("-3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "-3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.TimeLeft > TimeSpan.FromMinutes(56.9)).IsTrue();
        await Assert.That(timer.TimeLeft <= TimeSpan.FromMinutes(57)).IsTrue();
    }

    /// <summary>
    /// Tests that adjusting a running timer by an offset that would leave no time left fails and keeps the timer running.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerBeyondTimeLeftFails()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1m")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("-5m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "-5m");

        // Assert
        await Assert.That(actual).IsFalse();
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
    }

    /// <summary>
    /// Tests that adjusting a paused timer by an offset resumes the timer.
    /// </summary>
    [Test]
    public async Task AdjustPausedTimerResumesTimer()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!, startPaused: true)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Running);
    }

    /// <summary>
    /// Tests that adjusting a timer raises Adjusted with the adjusted timer state, followed by Resumed if the timer was
    /// paused.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AdjustRaisesAdjustedWithAdjustedTimerState(bool startPaused)
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!, startPaused)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        List<string> events = [];
        (DateTime EventTime, TimerState State, TimeSpan? TimeLeft, string Input)? adjusted = null;
        timer.Resumed += delegate { events.Add(nameof(TimerBase.Resumed)); };
        timer.Adjusted += (_, e) =>
        {
            events.Add(nameof(TimerBase.Adjusted));
            adjusted = (e.EventTime, timer.State, timer.TimeLeft, timer.TimerStartInput!);
        };

        // Act
        DateTime before = DateTime.Now;
        await Assert.That(timer.Adjust(offsets, "+3m")).IsTrue();

        // Assert
        await Assert.That(events).IsEquivalentTo(
            startPaused ? new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Resumed) } : new[] { nameof(TimerBase.Adjusted) },
            CollectionOrdering.Matching);
        await Assert.That(adjusted).IsNotNull();
        await Assert.That(adjusted.Value.EventTime >= before).IsTrue();
        await Assert.That(adjusted.Value.State).IsEqualTo(startPaused ? TimerState.Paused : TimerState.Running);
        await Assert.That(adjusted.Value.TimeLeft > TimeSpan.FromMinutes(62.9)).IsTrue();
        await Assert.That(adjusted.Value.Input).IsEqualTo("1h +3m");
    }

    /// <summary>
    /// Tests that an adjustment leaving a running timer to expire during the adjustment raises Adjusted for the
    /// adjusted iteration before Expired, and before Started for the next loop.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AdjustExpiringDuringAdjustmentRaisesAdjustedBeforeExpired(bool loopTimer)
    {
        // Arrange
        using Timer timer = new(new TimerOptions { LoopTimer = loopTimer });
        await Assert.That(timer.Start(TimerStart.FromString("2s")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("-1s", out IReadOnlyList<Offset> offsets)).IsTrue();

        List<string> events = [];
        uint? adjustedIteration = null;
        timer.Started += delegate { events.Add(nameof(TimerBase.Started)); };
        timer.Expired += delegate { events.Add(nameof(TimerBase.Expired)); };
        timer.Adjusted += delegate
        {
            events.Add(nameof(TimerBase.Adjusted));
            adjustedIteration = timer.Iteration;
        };

        // Let the adjusted timer expire while it is being adjusted.
        bool delayed = false;
        timer.PropertyChanged += (_, e) =>
        {
            if (!delayed && e.PropertyName == nameof(TimerBase.EndTime) && timer.EndTime is { } endTime)
            {
                delayed = true;
                System.Threading.Thread.Sleep(MathExtensions.Max(endTime - DateTime.Now, TimeSpan.Zero) + TimeSpan.FromMilliseconds(50));
            }
        };

        // Act
        await Assert.That(timer.Adjust(offsets, "-1s")).IsTrue();

        // Assert
        await Assert.That(delayed).IsTrue();
        await Assert.That(events).IsEquivalentTo(
            loopTimer
                ? new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Expired), nameof(TimerBase.Started) }
                : new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Expired) },
            CollectionOrdering.Matching);
        await Assert.That(adjustedIteration).IsEqualTo(1u);
    }

    /// <summary>
    /// Tests that a rejected adjustment raises no event.
    /// </summary>
    [Test]
    public async Task AdjustBeyondTimeLeftRaisesNoEvent()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1m")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("-5m", out IReadOnlyList<Offset> offsets)).IsTrue();
        bool raised = false;
        timer.Adjusted += delegate { raised = true; };

        // Act
        bool actual = timer.Adjust(offsets, "-5m");

        // Assert
        await Assert.That(actual).IsFalse();
        await Assert.That(raised).IsFalse();
    }

    /// <summary>
    /// Tests that the total adjustment made to a running timer is saved with the timer.
    /// </summary>
    [Test]
    public async Task AdjustedTimerSavesAdjustment()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();
        await Assert.That(timer.Adjust(offsets, "+3m")).IsTrue();

        // Act
        TimeSpan? adjustment = timer.ToTimerInfo().Adjustment;

        // Assert
        await Assert.That(adjustment).IsEqualTo(TimeSpan.FromMinutes(3));
    }

    /// <summary>
    /// Tests that every adjustment made to a running timer is kept in the timer input.
    /// </summary>
    [Test]
    public async Task AdjustedTimerKeepsEveryAdjustmentInInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("-10", out IReadOnlyList<Offset> first)).IsTrue();
        await Assert.That(timer.Adjust(first, "-10")).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> second)).IsTrue();

        // Act
        bool actual = timer.Adjust(second, "+3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.TimerStartInput).IsEqualTo("1h -10 +3m");
        await Assert.That(timer.ToTimerInfo().AdjustedInput).IsEqualTo("1h -10 +3m");
    }

    /// <summary>
    /// Tests that the displayed trigger time of a running timer is updated when the timer is adjusted.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerUpdatesDisplayedTriggerTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = true });
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.EndTime).IsNotNull();
        await Assert.That(timer.TimeExpiredAsString!.Contains(timer.EndTime.Value.ToLongTimeString())).IsTrue();
    }

    /// <summary>
    /// Tests that the displayed start of a time span timer with an offset, adjusted while running, is the calculated
    /// total time when the trigger time is not shown.
    /// </summary>
    [Test]
    public async Task AdjustRunningTimerUpdatesDisplayedStartInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = false });
        await Assert.That(timer.Start(TimerStart.FromString("1h-10")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.ToString()).Contains(TimeSpan.FromMinutes(53).ToNaturalString(CultureInfo.CurrentCulture, timer.Options.DigitalClockTime));
    }

    /// <summary>
    /// Tests that the displayed start of a date-time timer with an offset is the calculated end time when the trigger
    /// time is not shown.
    /// </summary>
    [Test]
    public async Task DateTimeTimerWithOffsetDisplaysCalculatedEndTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = false });

        // Act
        bool actual = timer.Start(TimerStart.FromString("until 22:00 + 5m")!);

        // Assert
        await Assert.That(actual).IsTrue();
        await Assert.That(timer.ToString()).Contains(DateTime.Today.AddHours(22).AddMinutes(5).ToLongTimeString());
    }

    /// <summary>
    /// Tests that the original input of a started timer is returned as is.
    /// </summary>
    [Test]
    public async Task OriginalInputOrTriggerTimeReturnsOriginalInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());

        // Act
        await Assert.That(timer.Start(TimerStart.FromString("1h-10")!)).IsTrue();

        // Assert
        await Assert.That(timer.OriginalInputOrTriggerTime).IsEqualTo("1h-10");
    }

    /// <summary>
    /// Tests that the trigger time is returned when a started timer has no original input.
    /// </summary>
    [Test]
    public async Task OriginalInputOrTriggerTimeReturnsTriggerTimeWithoutOriginalInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStartToken token = TimerStartToken.FromString("1h")!;
        token.OriginalInput = null;

        // Act
        await Assert.That(timer.Start(TimerStart.FromTimerStartInfo(new TimerStartInfo { TimerStartToken = token })!)).IsTrue();

        // Assert
        await Assert.That(timer.EndTime).IsNotNull();
        await Assert.That(timer.OriginalInputOrTriggerTime).Contains(timer.EndTime.Value.ToLongTimeString());
    }

    /// <summary>
    /// Tests that neither the original input nor the trigger time is returned for a stopped timer.
    /// </summary>
    [Test]
    public async Task OriginalInputOrTriggerTimeReturnsNullWhenStopped()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();

        // Act
        timer.Stop();

        // Assert
        await Assert.That(timer.OriginalInputOrTriggerTime).IsNull();
    }

    /// <summary>
    /// Tests that the trigger time of a running timer reflects an adjustment.
    /// </summary>
    [Test]
    public async Task TriggerTimeReflectsAdjustment()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();
        DateTime? initial = timer.TriggerTime;
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();

        // Act
        await Assert.That(timer.Adjust(offsets, "+3m")).IsTrue();

        // Assert
        await Assert.That(timer.TriggerTime).IsEqualTo(initial + TimeSpan.FromMinutes(3));
        await Assert.That(timer.TriggerTime).IsEqualTo(timer.EndTime);
    }

    /// <summary>
    /// Tests that the trigger time of a paused date-time timer is its fixed target including the adjustments.
    /// </summary>
    [Test]
    public async Task TriggerTimeOfPausedDateTimeTimerIsAdjustedFixedTarget()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("2099-01-01T10:00:00")!)).IsTrue();
        await Assert.That(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets)).IsTrue();
        await Assert.That(timer.Adjust(offsets, "+3m")).IsTrue();

        // Act
        timer.Pause();

        // Assert
        await Assert.That(timer.EndTime).IsNull();
        await Assert.That(timer.TriggerTime).IsEqualTo(new DateTime(2099, 1, 1, 10, 3, 0));
    }

    /// <summary>
    /// Tests that the trigger time of a paused time span timer is unknown.
    /// </summary>
    [Test]
    public async Task TriggerTimeOfPausedTimeSpanTimerIsUnknown()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        await Assert.That(timer.Start(TimerStart.FromString("1h")!)).IsTrue();

        // Act
        timer.Pause();

        // Assert
        await Assert.That(timer.TriggerTime).IsNull();
        await Assert.That(timer.TriggerTimeAsString).IsNull();
    }

    /// <summary>
    /// Tests that the trigger time of a timer expired yesterday within the last day is not shown as tomorrow.
    /// </summary>
    [Test]
    public async Task TriggerTimeAsStringOfTimerExpiredYesterdayShowsDate()
    {
        // Arrange
        DateTime endTime = DateTime.Today.AddSeconds(-1);
        using Timer timer = new(new TimerInfo { State = TimerState.Expired, EndTime = endTime });

        // Act
        string? actual = timer.TriggerTimeAsString;

        // Assert
        await Assert.That(actual).Contains(endTime.ToLongDateString());
    }

    /// <summary>
    /// Tests that a paused date-time timer notifies that its trigger time became unknown once it passes.
    /// </summary>
    [Test]
    public async Task PausedDateTimeTimerNotifiesWhenTriggerTimePasses()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        string input = DateTime.Now.AddSeconds(2).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        await Assert.That(timer.Start(TimerStart.FromString(input)!, startPaused: true)).IsTrue();
        await Assert.That(timer.TriggerTime).IsNotNull();

        DispatcherFrame frame = new();
        bool notified = false;
        timer.PropertyChanged += (_, e) =>
        {
            // A day label change near midnight is notified too, so wait for the trigger time to pass.
            if (e.PropertyName == nameof(Timer.TriggerTime) && timer.TriggerTime is null)
            {
                notified = true;
                frame.Continue = false;
            }
        };

        DispatcherTimer timeout = new() { Interval = TimeSpan.FromSeconds(10) };
        timeout.Tick += delegate { frame.Continue = false; };
        timeout.Start();

        // Act
        Dispatcher.PushFrame(frame);
        timeout.Stop();

        // Assert
        await Assert.That(notified).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Paused);
        await Assert.That(timer.TriggerTime).IsNull();
    }

    /// <summary>
    /// Tests that an expired timer ticks only while its <see cref="TimerBase.Tick"/> event is observed.
    /// </summary>
    [Test]
    public async Task ExpiredTimerTicksOnlyWhileObserved()
    {
        // Arrange
        using Timer timer = new(new TimerOptions()) { Interval = TimeSpan.FromMilliseconds(50) };
        DispatcherFrame expiredFrame = new();
        timer.Expired += delegate { expiredFrame.Continue = false; };
        await Assert.That(timer.Start(TimerStart.FromString("1 second")!)).IsTrue();
        Pump(expiredFrame, TimeSpan.FromSeconds(5));
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);

        int updates = 0;
        timer.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Timer.TimeExpired))
            {
                updates++;
            }
        };

        // Act
        Pump(new DispatcherFrame(), TimeSpan.FromMilliseconds(500));
        int unobservedUpdates = updates;

        bool ticked = false;
        EventHandler tickHandler = delegate { ticked = true; };
        timer.Tick += tickHandler;
        Pump(new DispatcherFrame(), TimeSpan.FromMilliseconds(500));

        timer.Tick -= tickHandler;
        updates = 0;
        Pump(new DispatcherFrame(), TimeSpan.FromMilliseconds(500));

        // Assert
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
        await Assert.That(unobservedUpdates).IsEqualTo(0);
        await Assert.That(ticked).IsTrue();
        await Assert.That(updates).IsEqualTo(0);
    }

    /// <summary>
    /// Tests that a timer expiring immediately on start does not tick while its <see cref="TimerBase.Tick"/> event is
    /// not observed.
    /// </summary>
    [Test]
    public async Task ImmediatelyExpiredTimerDoesNotTickWhileUnobserved()
    {
        // Arrange
        using Timer timer = new(new TimerOptions()) { Interval = TimeSpan.FromMilliseconds(50) };
        int updates = 0;
        timer.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Timer.TimeExpired))
            {
                updates++;
            }
        };

        // Act
        await Assert.That(timer.Start(TimerStart.Zero)).IsTrue();
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
        updates = 0;
        Pump(new DispatcherFrame(), TimeSpan.FromMilliseconds(500));

        // Assert
        await Assert.That(timer.State).IsEqualTo(TimerState.Expired);
        await Assert.That(updates).IsEqualTo(0);
    }

    private static void Pump(DispatcherFrame frame, TimeSpan timeout)
    {
        DispatcherTimer timeoutTimer = new() { Interval = timeout };
        timeoutTimer.Tick += delegate { frame.Continue = false; };
        timeoutTimer.Start();
        Dispatcher.PushFrame(frame);
        timeoutTimer.Stop();
    }
}
