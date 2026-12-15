using System;

namespace Hourglass.Windows;

/// <summary>
/// Specifies the menu icons to hide.
/// </summary>
[Flags]
public enum MenuIcons
{
    /// <summary>
    /// Specifies that all the menu icons are shown.
    /// </summary>
    None = 0,

    /// <summary>
    /// Hides the icons in the timer window context menu.
    /// </summary>
    ContextMenu = 1 << 0,

    /// <summary>
    /// Hides the icons in the notification area icon context menu, including the timer icons.
    /// </summary>
    NotificationAreaMenu = 1 << 1,

    /// <summary>
    /// Hides the icons next to the timers in the notification area icon context menu.
    /// </summary>
    NotificationAreaMenuTimers = 1 << 2,

    /// <summary>
    /// Hides all the menu icons.
    /// </summary>
    All = ContextMenu | NotificationAreaMenu | NotificationAreaMenuTimers
}
