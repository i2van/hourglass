using System.Linq;
using System.Threading.Tasks;

using Hourglass.Managers;

using TUnit.Assertions.Enums;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="TimerEventAppManager"/> class.
/// </summary>
public sealed class TimerEventAppManagerTest
{
    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.ParseEvents"/> returns the known case-insensitive events in the <see
    /// cref="TimerEventAppManager.Events"/> order.
    /// </summary>
    [Test]
    public async Task ParseEventsReturnsKnownEventsInOrder()
    {
        // Act
        string[] actual = [.. TimerEventAppManager.ParseEvents(" expired ,Unknown,started,,Started")];

        // Assert
        await Assert.That(actual).IsEquivalentTo(new[] { "Started", "Expired" }, CollectionOrdering.Matching);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.ParseEvents"/> returns all events if there are no known events.
    /// </summary>
    /// <param name="events">The comma-separated event names.</param>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments(" , Unknown")]
    public async Task ParseEventsWithoutKnownEventsReturnsAllEvents(string? events)
    {
        // Act
        string[] actual = [.. TimerEventAppManager.ParseEvents(events)];

        // Assert
        await Assert.That(actual).IsEquivalentTo(TimerEventAppManager.Events.ToArray(), CollectionOrdering.Matching);
    }

    /// <summary>
    /// Tests that <see cref="TimerEventAppManager.FormatEvents"/> returns the known events in the <see
    /// cref="TimerEventAppManager.Events"/> order, or all the events if none of the events are specified.
    /// </summary>
    [Test]
    public async Task FormatEventsReturnsKnownEventsInOrderOrAllForNone()
    {
        // Arrange
        string allEvents = string.Join(",", TimerEventAppManager.Events);

        // Act & Assert
        await Assert.That(TimerEventAppManager.FormatEvents(["expired", "Unknown", "Started"])).IsEqualTo("Started,Expired");
        await Assert.That(TimerEventAppManager.FormatEvents(TimerEventAppManager.Events)).IsEqualTo(allEvents);
        await Assert.That(TimerEventAppManager.FormatEvents(["Unknown"])).IsEqualTo(allEvents);
    }
}
