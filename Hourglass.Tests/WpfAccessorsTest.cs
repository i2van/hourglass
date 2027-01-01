using System.Threading.Tasks;
using System.Windows.Controls;

namespace Hourglass.Tests;

// Fails if the WPF internals used by WpfAccessors are changed.
public sealed class WpfAccessorsTest
{
    [Test]
    public async Task CreateContextMenuEventArgsWithOpeningReturnsOpeningEvent()
    {
        object source = new();

        ContextMenuEventArgs actual = WpfAccessors.CreateContextMenuEventArgs(source, true);

        await Assert.That(actual.RoutedEvent).IsSameReferenceAs(ContextMenuService.ContextMenuOpeningEvent);
        await Assert.That(actual.Source).IsSameReferenceAs(source);
    }

    [Test]
    public async Task CreateContextMenuEventArgsWithoutOpeningReturnsClosingEvent()
    {
        object source = new();

        ContextMenuEventArgs actual = WpfAccessors.CreateContextMenuEventArgs(source, false);

        await Assert.That(actual.RoutedEvent).IsSameReferenceAs(ContextMenuService.ContextMenuClosingEvent);
        await Assert.That(actual.Source).IsSameReferenceAs(source);
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task CreateContextMenuEventArgsReturnsNoCursorPosition(bool opening)
    {
        ContextMenuEventArgs actual = WpfAccessors.CreateContextMenuEventArgs(new object(), opening);

        // The same as for a context menu opened by the keyboard.
        await Assert.That(actual.CursorLeft).IsEqualTo(-1);
        await Assert.That(actual.CursorTop).IsEqualTo(-1);
    }
}