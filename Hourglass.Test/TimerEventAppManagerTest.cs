using System.Linq;

using Hourglass.Managers;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hourglass.Test;

/// <summary>
/// Contains tests for the <see cref="TimerEventAppManager"/> class.
/// </summary>
[TestClass]
public sealed class TimerEventAppManagerTest
{
    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.ParseEvents"/> returns the known case-insensitive events in the <see
    /// cref="TimerEventAppManager.Events"/> order.
    /// </summary>
    [TestMethod]
    public void ParseEventsReturnsKnownEventsInOrder()
    {
        // Act
        string[] actual = [.. TimerEventAppManager.ParseEvents(" expired ,Unknown,started,,Started")];

        // Assert
        CollectionAssert.AreEqual(new[] { "Started", "Expired" }, actual);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.ParseEvents"/> returns all events if there are no known events.
    /// </summary>
    /// <param name="events">The comma-separated event names.</param>
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" , Unknown")]
    public void ParseEventsWithoutKnownEventsReturnsAllEvents(string? events)
    {
        // Act
        string[] actual = [.. TimerEventAppManager.ParseEvents(events)];

        // Assert
        CollectionAssert.AreEqual(TimerEventAppManager.Events.ToArray(), actual);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.FormatEvents"/> returns the known events in the <see
    /// cref="TimerEventAppManager.Events"/> order, or all the events if none of the events are specified.
    /// </summary>
    [TestMethod]
    public void FormatEventsReturnsKnownEventsInOrderOrAllForNone()
    {
        // Arrange
        string allEvents = string.Join(",", TimerEventAppManager.Events);

        // Act & Assert
        Assert.AreEqual("Started,Expired", TimerEventAppManager.FormatEvents(["expired", "Unknown", "Started"]));
        Assert.AreEqual(allEvents, TimerEventAppManager.FormatEvents(TimerEventAppManager.Events));
        Assert.AreEqual(allEvents, TimerEventAppManager.FormatEvents(["Unknown"]));
    }
}
