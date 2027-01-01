using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace Hourglass;

/// <summary>
/// Accesses the non-public members of WPF.
/// </summary>
/// <remarks>
/// The signatures must match the WPF ones exactly, otherwise <see cref="System.MissingMethodException"/> is thrown on the
/// first call.
/// </remarks>
internal static class WpfAccessors
{
    /// <summary>
    /// Creates the data of the event raised when a context menu is opened or closed.
    /// </summary>
    /// <param name="source">The source of the event.</param>
    /// <param name="opening"><see langword="true"/> if the context menu is opening, or <see langword="false"/> if it is
    /// closing.</param>
    /// <returns>The event data.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    public static extern ContextMenuEventArgs CreateContextMenuEventArgs(object source, bool opening);
}
