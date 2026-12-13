using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Parsing;
using Hourglass.Serialization;
using Hourglass.Timing;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hourglass.Test;

/// <summary>
/// Contains tests for the <see cref="Timer"/> class.
/// </summary>
[TestClass]
public sealed class TimerTest
{
    [TestMethod]
    [DataRow(TimerState.Running)]
    [DataRow(TimerState.Paused)]
    [DataRow(TimerState.Expired)]
    public void RestartRaisesOnlyRestartedWithNewTimerState(TimerState initialState)
    {
        using Timer timer = new(new TimerOptions());
        TimerStart? startTime = initialState == TimerState.Expired ? TimerStart.FromString("2h") : null;
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!, initialState == TimerState.Paused, startTime));
        Assert.AreEqual(initialState, timer.State);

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

        CollectionAssert.AreEqual(new[] { nameof(TimerBase.Restarted) }, events);
        Assert.IsNotNull(restartedInfo);
        Assert.AreEqual(TimerState.Running, restartedInfo.State);
        Assert.AreEqual(2u, restartedInfo.Iteration);
        Assert.AreEqual(TimeSpan.FromHours(1), restartedInfo.TotalTime);
        Assert.AreEqual(restartedInfo.TotalTime, restartedInfo.EndTime - restartedInfo.StartTime);
        Assert.AreEqual("1h", restartedInfo.TimerStart?.TimerStartToken?.OriginalInput);

        timer.Stop();

        CollectionAssert.AreEqual(new[] { nameof(TimerBase.Restarted), nameof(TimerBase.Stopped) }, events);
    }

    [TestMethod]
    public void RestartWithImmediateExpiryRaisesRestartedThenExpired()
    {
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.Zero));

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

        CollectionAssert.AreEqual(new[] { nameof(TimerBase.Restarted), nameof(TimerBase.Expired) }, events);
        Assert.AreEqual(TimerState.Running, restartedState);
        Assert.AreEqual(TimerState.Expired, timer.State);
    }

    /// <summary>
    /// Tests that starting a timer at an explicit start time whose end is already past marks the timer as expired.
    /// </summary>
    [TestMethod]
    public void StartWithExplicitStartAfterEndMarksTimerExpired()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart timerStart = TimerStart.FromString("1h")!;
        TimerStart startTime = TimerStart.FromString("2h")!;

        // Act
        bool actual = timer.Start(timerStart, false, startTime);

        // Assert
        Assert.IsTrue(actual);
        Assert.AreEqual(TimerState.Expired, timer.State);
        Assert.AreEqual(TimeSpan.Zero, timer.TimeLeft);
    }

    /// <summary>
    /// Tests that starting a timer at an explicit start time whose end is in the future leaves the timer running with the
    /// remaining time.
    /// </summary>
    [TestMethod]
    public void StartWithExplicitStartBeforeEndLeavesTimerRunning()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart timerStart = TimerStart.FromString("5h")!;
        TimerStart startTime = TimerStart.FromString("2h")!;

        // Act
        bool actual = timer.Start(timerStart, false, startTime);

        // Assert
        Assert.IsTrue(actual);
        Assert.AreEqual(TimerState.Running, timer.State);
        Assert.IsTrue(timer.TimeLeft > TimeSpan.FromHours(2.9));
        Assert.IsTrue(timer.TimeLeft <= TimeSpan.FromHours(3));
    }

    /// <summary>
    /// Tests that the Started event of a timer started at an explicit start time in the past sees the elapsed and
    /// remaining time counted from that start time.
    /// </summary>
    [TestMethod]
    public void StartWithExplicitStartRaisesStartedWithCurrentTimes()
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
        Assert.IsTrue(actual);
        Assert.IsTrue(startedTimeElapsed >= TimeSpan.FromHours(2));
        Assert.IsTrue(startedTimeElapsed < TimeSpan.FromHours(2.1));
        Assert.IsTrue(startedTimeLeft > TimeSpan.FromHours(2.9));
        Assert.IsTrue(startedTimeLeft <= TimeSpan.FromHours(3));
    }

    /// <summary>
    /// Tests that the timer events carry the time the timer state was computed for, so the event time is consistent
    /// with the time left.
    /// </summary>
    [TestMethod]
    public void TimerEventsCarryEventTimeOfTimerState()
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
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        timer.Pause();
        timer.Resume();
        timer.Stop();

        // Assert
        DateTime after = DateTime.Now;
        CollectionAssert.AreEqual(
            new[] { nameof(TimerBase.Started), nameof(TimerBase.Paused), nameof(TimerBase.Resumed), nameof(TimerBase.Stopped) },
            events.ConvertAll(static e => e.Name));

        foreach ((string _, DateTime eventTime, DateTime? endTime, TimeSpan? timeLeft) in events)
        {
            Assert.IsTrue(eventTime >= before && eventTime <= after);

            if (endTime is not null)
            {
                Assert.AreEqual(endTime - eventTime, timeLeft);
            }
        }
    }

    /// <summary>
    /// Tests that the Stopped event carries the timer state before the stop, so a reset expired timer is distinguished
    /// from a stopped running or paused timer.
    /// </summary>
    [TestMethod]
    [DataRow(TimerState.Running)]
    [DataRow(TimerState.Paused)]
    [DataRow(TimerState.Expired)]
    public void StoppedEventCarriesPreviousState(TimerState initialState)
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStart? startTime = initialState == TimerState.Expired ? TimerStart.FromString("2h") : null;
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!, initialState == TimerState.Paused, startTime));
        Assert.AreEqual(initialState, timer.State);

        TimerState? previousState = null;
        timer.Stopped += (_, e) => previousState = e.PreviousState;

        // Act
        timer.Stop();

        // Assert
        Assert.AreEqual(initialState, previousState);
    }

    /// <summary>
    /// Tests that the Restarted event carries the time the timer state was computed for.
    /// </summary>
    [TestMethod]
    public void RestartedEventCarriesEventTimeOfTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        (DateTime EventTime, DateTime? EndTime, TimeSpan? TimeLeft)? restarted = null;
        timer.Restarted += (_, e) => restarted = (e.EventTime, timer.EndTime, timer.TimeLeft);
        DateTime before = DateTime.Now;

        // Act
        timer.Restart();

        // Assert
        DateTime after = DateTime.Now;
        Assert.IsNotNull(restarted);
        Assert.IsTrue(restarted.Value.EventTime >= before && restarted.Value.EventTime <= after);
        Assert.AreEqual(restarted.Value.EndTime - restarted.Value.EventTime, restarted.Value.TimeLeft);
    }

    /// <summary>
    /// Tests that <see cref="TimerBase.Update"/> returns the time the refreshed timer state is computed for, so the
    /// event raised for a timer replaced rather than stopped carries the current timer data.
    /// </summary>
    [TestMethod]
    public void UpdateReturnsTimeOfRefreshedTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        System.Threading.Thread.Sleep(50);

        // Act
        DateTime now = timer.Update();

        // Assert
        Assert.AreEqual(timer.EndTime - now, timer.TimeLeft);
        Assert.AreEqual(now - timer.StartTime, timer.TimeElapsed);
    }

    /// <summary>
    /// Tests that <see cref="TimerBase.Update"/> returns the time the looped timer state is computed for, even if an
    /// Expired event handler delays the loop.
    /// </summary>
    [TestMethod]
    public void UpdateReturnsTimeOfLoopedTimerState()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { LoopTimer = true });
        Assert.IsTrue(timer.Start(TimerStart.FromString("1s")!));
        System.Threading.Thread.Sleep(1100);
        timer.Expired += static delegate { System.Threading.Thread.Sleep(200); };

        // Act
        DateTime now = timer.Update();

        // Assert
        Assert.AreEqual(TimerState.Running, timer.State);
        Assert.AreEqual(2u, timer.Iteration);
        Assert.IsTrue(now >= timer.StartTime);
        Assert.AreEqual(timer.EndTime - now, timer.TimeLeft);
    }

    /// <summary>
    /// Tests that the Expired event carries the expiry time, even if an earlier event handler delays the later ones.
    /// </summary>
    [TestMethod]
    public void ExpiredEventCarriesExpiryTimeDespiteDelayingHandler()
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
        Assert.IsTrue(timer.Start(TimerStart.Zero));

        // Assert
        Assert.AreEqual(TimerState.Expired, timer.State);
        Assert.IsNotNull(eventTime);
        Assert.IsNotNull(delayedUntil);
        Assert.IsTrue(eventTime >= before);
        Assert.IsTrue(eventTime >= endTime);
        Assert.IsTrue(eventTime < delayedUntil);
    }

    /// <summary>
    /// Tests that the Resumed event of a date-time timer sees the fixed end time rather than one shifted by the pause.
    /// </summary>
    [TestMethod]
    public void ResumeDateTimeTimerRaisesResumedWithFixedEndTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        string deadline = DateTime.Now.AddHours(2).ToString("HH:mm", CultureInfo.InvariantCulture);
        Assert.IsTrue(timer.Start(TimerStart.FromString($"until {deadline}")!));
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
        Assert.AreEqual(TimerState.Running, timer.State);
        Assert.AreEqual(fixedEnd, resumedEndTime);
        Assert.AreEqual(fixedEnd, timer.EndTime);
        Assert.AreEqual(resumedEndTime - resumedStartTime, resumedTotalTime);
        Assert.IsTrue(resumedTimeLeft <= fixedEnd - beforeResume);
    }

    /// <summary>
    /// Tests that adjusting a running timer by a positive offset adds the offset to the time left.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerWithPositiveOffsetAddsTimeLeft()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        Assert.IsTrue(actual);
        Assert.AreEqual(TimerState.Running, timer.State);
        Assert.IsTrue(timer.TimeLeft > TimeSpan.FromMinutes(62.9));
        Assert.IsTrue(timer.TimeLeft <= TimeSpan.FromMinutes(63));
    }

    /// <summary>
    /// Tests that a chain of offsets on a running timer is applied in order, so <c>+3m-1m</c> adds a net 2 minutes.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerWithChainedOffsetsAppliesAllOffsets()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m-1m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "+3m-1m");
        Assert.IsTrue(timer.TimeLeft <= TimeSpan.FromMinutes(62));
    }

    /// <summary>
    /// Tests that a chain of offsets is rejected as a whole when its result would leave no time left, so the timer is unchanged.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerWithChainedOffsetsLeavingNoTimeLeftLeavesTimerUnchanged()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1m")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+1m-5m", out IReadOnlyList<Offset> offsets));
        TimeSpan before = timer.TimeLeft!.Value;

        // Act
        bool actual = timer.Adjust(offsets, "+1m-5m");
        Assert.AreEqual(TimerState.Running, timer.State);
        Assert.IsTrue(timer.TimeLeft <= before);
        Assert.IsTrue(timer.TimeLeft > before - TimeSpan.FromSeconds(1));
    }

    /// <summary>
    /// Tests that adjusting a running timer by a negative offset subtracts the offset from the time left.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerWithNegativeOffsetSubtractsTimeLeft()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("-3m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "-3m");

        // Assert
        Assert.IsTrue(actual);
        Assert.IsTrue(timer.TimeLeft > TimeSpan.FromMinutes(56.9));
        Assert.IsTrue(timer.TimeLeft <= TimeSpan.FromMinutes(57));
    }

    /// <summary>
    /// Tests that adjusting a running timer by an offset that would leave no time left fails and keeps the timer running.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerBeyondTimeLeftFails()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1m")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("-5m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "-5m");

        // Assert
        Assert.IsFalse(actual);
        Assert.AreEqual(TimerState.Running, timer.State);
    }

    /// <summary>
    /// Tests that adjusting a paused timer by an offset resumes the timer.
    /// </summary>
    [TestMethod]
    public void AdjustPausedTimerResumesTimer()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!, startPaused: true));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        Assert.IsTrue(actual);
        Assert.AreEqual(TimerState.Running, timer.State);
    }

    /// <summary>
    /// Tests that adjusting a timer raises Adjusted with the adjusted timer state, followed by Resumed if the timer was
    /// paused.
    /// </summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void AdjustRaisesAdjustedWithAdjustedTimerState(bool startPaused)
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!, startPaused));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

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
        Assert.IsTrue(timer.Adjust(offsets, "+3m"));

        // Assert
        CollectionAssert.AreEqual(
            startPaused ? new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Resumed) } : new[] { nameof(TimerBase.Adjusted) },
            events);
        Assert.IsNotNull(adjusted);
        Assert.IsTrue(adjusted.Value.EventTime >= before);
        Assert.AreEqual(startPaused ? TimerState.Paused : TimerState.Running, adjusted.Value.State);
        Assert.IsTrue(adjusted.Value.TimeLeft > TimeSpan.FromMinutes(62.9));
        Assert.AreEqual("1h +3m", adjusted.Value.Input);
    }

    /// <summary>
    /// Tests that an adjustment leaving a running timer to expire during the adjustment raises Adjusted for the
    /// adjusted iteration before Expired, and before Started for the next loop.
    /// </summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void AdjustExpiringDuringAdjustmentRaisesAdjustedBeforeExpired(bool loopTimer)
    {
        // Arrange
        using Timer timer = new(new TimerOptions { LoopTimer = loopTimer });
        Assert.IsTrue(timer.Start(TimerStart.FromString("2s")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("-1s", out IReadOnlyList<Offset> offsets));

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
        Assert.IsTrue(timer.Adjust(offsets, "-1s"));

        // Assert
        Assert.IsTrue(delayed);
        CollectionAssert.AreEqual(
            loopTimer
                ? new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Expired), nameof(TimerBase.Started) }
                : new[] { nameof(TimerBase.Adjusted), nameof(TimerBase.Expired) },
            events);
        Assert.AreEqual(1u, adjustedIteration);
    }

    /// <summary>
    /// Tests that a rejected adjustment raises no event.
    /// </summary>
    [TestMethod]
    public void AdjustBeyondTimeLeftRaisesNoEvent()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1m")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("-5m", out IReadOnlyList<Offset> offsets));
        bool raised = false;
        timer.Adjusted += delegate { raised = true; };

        // Act
        bool actual = timer.Adjust(offsets, "-5m");

        // Assert
        Assert.IsFalse(actual);
        Assert.IsFalse(raised);
    }

    /// <summary>
    /// Tests that the total adjustment made to a running timer is saved with the timer.
    /// </summary>
    [TestMethod]
    public void AdjustedTimerSavesAdjustment()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));
        Assert.IsTrue(timer.Adjust(offsets, "+3m"));

        // Act
        TimeSpan? adjustment = timer.ToTimerInfo().Adjustment;

        // Assert
        Assert.AreEqual(TimeSpan.FromMinutes(3), adjustment);
    }

    /// <summary>
    /// Tests that every adjustment made to a running timer is kept in the timer input.
    /// </summary>
    [TestMethod]
    public void AdjustedTimerKeepsEveryAdjustmentInInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("-10", out IReadOnlyList<Offset> first));
        Assert.IsTrue(timer.Adjust(first, "-10"));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> second));

        // Act
        bool actual = timer.Adjust(second, "+3m");

        // Assert
        Assert.IsTrue(actual);
        Assert.AreEqual("1h -10 +3m", timer.TimerStartInput);
        Assert.AreEqual("1h -10 +3m", timer.ToTimerInfo().AdjustedInput);
    }

    /// <summary>
    /// Tests that the displayed trigger time of a running timer is updated when the timer is adjusted.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerUpdatesDisplayedTriggerTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = true });
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        Assert.IsTrue(actual);
        Assert.IsNotNull(timer.EndTime);
        Assert.IsTrue(timer.TimeExpiredAsString!.Contains(timer.EndTime.Value.ToLongTimeString()));
    }

    /// <summary>
    /// Tests that the displayed start of a time span timer with an offset, adjusted while running, is the calculated
    /// total time when the trigger time is not shown.
    /// </summary>
    [TestMethod]
    public void AdjustRunningTimerUpdatesDisplayedStartInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = false });
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h-10")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

        // Act
        bool actual = timer.Adjust(offsets, "+3m");

        // Assert
        Assert.IsTrue(actual);
        StringAssert.Contains(timer.ToString(), TimeSpan.FromMinutes(53).ToNaturalString(CultureInfo.CurrentCulture, timer.Options.DigitalClockTime));
    }

    /// <summary>
    /// Tests that the displayed start of a date-time timer with an offset is the calculated end time when the trigger
    /// time is not shown.
    /// </summary>
    [TestMethod]
    public void DateTimeTimerWithOffsetDisplaysCalculatedEndTime()
    {
        // Arrange
        using Timer timer = new(new TimerOptions { ShowTriggerTime = false });

        // Act
        bool actual = timer.Start(TimerStart.FromString("until 22:00 + 5m")!);

        // Assert
        Assert.IsTrue(actual);
        StringAssert.Contains(timer.ToString(), DateTime.Today.AddHours(22).AddMinutes(5).ToLongTimeString());
    }

    /// <summary>
    /// Tests that the original input of a started timer is returned as is.
    /// </summary>
    [TestMethod]
    public void OriginalInputOrTriggerTimeReturnsOriginalInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());

        // Act
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h-10")!));

        // Assert
        Assert.AreEqual("1h-10", timer.OriginalInputOrTriggerTime);
    }

    /// <summary>
    /// Tests that the trigger time is returned when a started timer has no original input.
    /// </summary>
    [TestMethod]
    public void OriginalInputOrTriggerTimeReturnsTriggerTimeWithoutOriginalInput()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        TimerStartToken token = TimerStartToken.FromString("1h")!;
        token.OriginalInput = null;

        // Act
        Assert.IsTrue(timer.Start(TimerStart.FromTimerStartInfo(new TimerStartInfo { TimerStartToken = token })!));

        // Assert
        Assert.IsNotNull(timer.EndTime);
        StringAssert.Contains(timer.OriginalInputOrTriggerTime, timer.EndTime.Value.ToLongTimeString());
    }

    /// <summary>
    /// Tests that neither the original input nor the trigger time is returned for a stopped timer.
    /// </summary>
    [TestMethod]
    public void OriginalInputOrTriggerTimeReturnsNullWhenStopped()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));

        // Act
        timer.Stop();

        // Assert
        Assert.IsNull(timer.OriginalInputOrTriggerTime);
    }

    /// <summary>
    /// Tests that the trigger time of a running timer reflects an adjustment.
    /// </summary>
    [TestMethod]
    public void TriggerTimeReflectsAdjustment()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));
        DateTime? initial = timer.TriggerTime;
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));

        // Act
        Assert.IsTrue(timer.Adjust(offsets, "+3m"));

        // Assert
        Assert.AreEqual(initial + TimeSpan.FromMinutes(3), timer.TriggerTime);
        Assert.AreEqual(timer.EndTime, timer.TriggerTime);
    }

    /// <summary>
    /// Tests that the trigger time of a paused date-time timer is its fixed target including the adjustments.
    /// </summary>
    [TestMethod]
    public void TriggerTimeOfPausedDateTimeTimerIsAdjustedFixedTarget()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("2099-01-01T10:00:00")!));
        Assert.IsTrue(TimerStartToken.TryParseLeadingOffsets("+3m", out IReadOnlyList<Offset> offsets));
        Assert.IsTrue(timer.Adjust(offsets, "+3m"));

        // Act
        timer.Pause();

        // Assert
        Assert.IsNull(timer.EndTime);
        Assert.AreEqual(new DateTime(2099, 1, 1, 10, 3, 0), timer.TriggerTime);
    }

    /// <summary>
    /// Tests that the trigger time of a paused time span timer is unknown.
    /// </summary>
    [TestMethod]
    public void TriggerTimeOfPausedTimeSpanTimerIsUnknown()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        Assert.IsTrue(timer.Start(TimerStart.FromString("1h")!));

        // Act
        timer.Pause();

        // Assert
        Assert.IsNull(timer.TriggerTime);
        Assert.IsNull(timer.TriggerTimeAsString);
    }

    /// <summary>
    /// Tests that the trigger time of a timer expired yesterday within the last day is not shown as tomorrow.
    /// </summary>
    [TestMethod]
    public void TriggerTimeAsStringOfTimerExpiredYesterdayShowsDate()
    {
        // Arrange
        DateTime endTime = DateTime.Today.AddSeconds(-1);
        using Timer timer = new(new TimerInfo { State = TimerState.Expired, EndTime = endTime });

        // Act
        string? actual = timer.TriggerTimeAsString;

        // Assert
        StringAssert.Contains(actual, endTime.ToLongDateString());
    }

    /// <summary>
    /// Tests that a paused date-time timer notifies that its trigger time became unknown once it passes.
    /// </summary>
    [TestMethod]
    public void PausedDateTimeTimerNotifiesWhenTriggerTimePasses()
    {
        // Arrange
        using Timer timer = new(new TimerOptions());
        string input = DateTime.Now.AddSeconds(2).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        Assert.IsTrue(timer.Start(TimerStart.FromString(input)!, startPaused: true));
        Assert.IsNotNull(timer.TriggerTime);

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
        Assert.IsTrue(notified);
        Assert.AreEqual(TimerState.Paused, timer.State);
        Assert.IsNull(timer.TriggerTime);
    }

    /// <summary>
    /// Tests that an expired timer ticks only while its <see cref="TimerBase.Tick"/> event is observed.
    /// </summary>
    [TestMethod]
    public void ExpiredTimerTicksOnlyWhileObserved()
    {
        // Arrange
        using Timer timer = new(new TimerOptions()) { Interval = TimeSpan.FromMilliseconds(50) };
        DispatcherFrame expiredFrame = new();
        timer.Expired += delegate { expiredFrame.Continue = false; };
        Assert.IsTrue(timer.Start(TimerStart.FromString("1 second")!));
        Pump(expiredFrame, TimeSpan.FromSeconds(5));
        Assert.AreEqual(TimerState.Expired, timer.State);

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
        Assert.AreEqual(TimerState.Expired, timer.State);
        Assert.AreEqual(0, unobservedUpdates);
        Assert.IsTrue(ticked);
        Assert.AreEqual(0, updates);
    }

    /// <summary>
    /// Tests that a timer expiring immediately on start does not tick while its <see cref="TimerBase.Tick"/> event is
    /// not observed.
    /// </summary>
    [TestMethod]
    public void ImmediatelyExpiredTimerDoesNotTickWhileUnobserved()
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
        Assert.IsTrue(timer.Start(TimerStart.Zero));
        Assert.AreEqual(TimerState.Expired, timer.State);
        updates = 0;
        Pump(new DispatcherFrame(), TimeSpan.FromMilliseconds(500));

        // Assert
        Assert.AreEqual(TimerState.Expired, timer.State);
        Assert.AreEqual(0, updates);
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
