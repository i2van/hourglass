using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hourglass.Windows;

/// <summary>
/// A context menu displayed by Windows, so it has the native look.
/// </summary>
/// <remarks>
/// Replaces the <c>System.Windows.Forms.ContextMenu</c>, which is not available in .NET.
/// </remarks>
internal sealed partial class NativeContextMenu : IDisposable
{
    private const uint MIIM_STATE = 0x00000001;
    private const uint MIIM_ID = 0x00000002;
    private const uint MIIM_STRING = 0x00000040;
    private const uint MIIM_BITMAP = 0x00000080;
    private const uint MIIM_FTYPE = 0x00000100;

    private const uint MFT_SEPARATOR = 0x00000800;
    private const uint MFS_CHECKED = 0x00000008;

    private const uint MIM_STYLE = 0x00000010;
    private const uint MNS_CHECKORBMP = 0x04000000;

    private const uint TPM_RIGHTALIGN = 0x0008;
    private const uint TPM_VERTICAL = 0x0040;
    private const uint TPM_RETURNCMD = 0x0100;

    private const uint WM_NULL = 0x0000;

    /// <summary>
    /// The window that owns the displayed menu.
    /// </summary>
    private readonly NativeWindow _owner = new();

    /// <summary>
    /// The menu items. The command identifier of a menu item is its index plus one.
    /// </summary>
    private readonly List<NativeMenuItem> _items = [];

    /// <summary>
    /// The native menu handle.
    /// </summary>
    private IntPtr _menu;

    /// <summary>
    /// Initializes a new instance of the <see cref="NativeContextMenu"/> class.
    /// </summary>
    public NativeContextMenu()
    {
        _owner.CreateHandle(new());
    }

    /// <summary>
    /// Gets the menu items.
    /// </summary>
    public IReadOnlyList<NativeMenuItem> Items => _items;

    /// <summary>
    /// Gets a value indicating whether the menu is displayed.
    /// </summary>
    public bool IsOpen { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the menu has been disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <summary>
    /// Replaces the menu items.
    /// </summary>
    /// <param name="items">The menu items.</param>
    public unsafe void SetItems(IEnumerable<NativeMenuItem> items)
    {
        DestroyMenu();

        _menu = CreatePopupMenu();

        // The check mark and the icon share the same space.
        MENUINFO menuInfo = new()
        {
            cbSize = (uint)Marshal.SizeOf<MENUINFO>(),
            fMask = MIM_STYLE,
            dwStyle = MNS_CHECKORBMP
        };

        SetMenuInfo(_menu, ref menuInfo);

        foreach (NativeMenuItem item in items)
        {
            MENUITEMINFO menuItemInfo = NewMenuItemInfo(MIIM_FTYPE | MIIM_ID | MIIM_STATE);

            menuItemInfo.wID = (uint)_items.Count + 1;

            if (item.IsSeparator)
            {
                menuItemInfo.fType = MFT_SEPARATOR;
            }
            else
            {
                menuItemInfo.fMask |= MIIM_STRING;
                menuItemInfo.fState = item.Checked ? MFS_CHECKED : 0;
            }

            fixed (char* text = item.Text)
            {
                menuItemInfo.dwTypeData = text;
                InsertMenuItem(_menu, (uint)_items.Count, true, ref menuItemInfo);
            }

            _items.Add(item);
        }
    }

    /// <summary>
    /// Sets the menu item text. The displayed menu is updated.
    /// </summary>
    /// <param name="item">A menu item.</param>
    /// <param name="text">The menu item text.</param>
    public unsafe void SetItemText(NativeMenuItem item, string text)
    {
        if (item.Text == text)
        {
            return;
        }

        item.Text = text;

        MENUITEMINFO menuItemInfo = NewMenuItemInfo(MIIM_STRING);

        fixed (char* typeData = text)
        {
            menuItemInfo.dwTypeData = typeData;
            SetMenuItemInfo(_menu, (uint)_items.IndexOf(item), true, ref menuItemInfo);
        }
    }

    /// <summary>
    /// Sets the menu item icon.
    /// </summary>
    /// <param name="item">A menu item.</param>
    /// <param name="bitmap">A premultiplied alpha bitmap handle. The bitmap is not owned by the menu.</param>
    public void SetItemBitmap(NativeMenuItem item, IntPtr bitmap)
    {
        MENUITEMINFO menuItemInfo = NewMenuItemInfo(MIIM_BITMAP);
        menuItemInfo.hbmpItem = bitmap;

        SetMenuItemInfo(_menu, (uint)_items.IndexOf(item), true, ref menuItemInfo);
    }

    /// <summary>
    /// Displays the menu at the cursor position and waits until it is closed.
    /// </summary>
    /// <returns>The clicked menu item, or <c>null</c> if the menu was dismissed.</returns>
    public NativeMenuItem? Show()
    {
        System.Drawing.Point position = Cursor.Position;

        IsOpen = true;

        try
        {
            // The menu does not close when the user clicks elsewhere unless its owner is the foreground window.
            NativeMethods.SetForegroundWindow(_owner.Handle);

            int id = TrackPopupMenuEx(_menu, TPM_VERTICAL | TPM_RIGHTALIGN | TPM_RETURNCMD, position.X, position.Y, _owner.Handle, IntPtr.Zero);

            // Forces a task switch, otherwise the next menu can close immediately. See TrackPopupMenuEx remarks.
            PostMessage(_owner.Handle, WM_NULL, IntPtr.Zero, IntPtr.Zero);

            return id > 0 && id <= _items.Count ? _items[id - 1] : null;
        }
        finally
        {
            IsOpen = false;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (IsDisposed)
        {
            return;
        }

        IsDisposed = true;

        DestroyMenu();
        _owner.DestroyHandle();
    }

    /// <summary>
    /// Destroys the native menu and removes the menu items.
    /// </summary>
    private void DestroyMenu()
    {
        _items.Clear();

        if (_menu != IntPtr.Zero)
        {
            DestroyMenu(_menu);
            _menu = IntPtr.Zero;
        }
    }

    private static MENUITEMINFO NewMenuItemInfo(uint mask) =>
        new()
        {
            cbSize = (uint)Marshal.SizeOf<MENUITEMINFO>(),
            fMask = mask
        };

    /// <summary>
    /// Contains information about a menu item.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct MENUITEMINFO
    {
        public uint cbSize;
        public uint fMask;
        public uint fType;
        public uint fState;
        public uint wID;
        public IntPtr hSubMenu;
        public IntPtr hbmpChecked;
        public IntPtr hbmpUnchecked;
        public IntPtr dwItemData;
        public char* dwTypeData;
        public uint cch;
        public IntPtr hbmpItem;
    }

    /// <summary>
    /// Contains information about a menu.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct MENUINFO
    {
        public uint cbSize;
        public uint fMask;
        public uint dwStyle;
        public uint cyMax;
        public IntPtr hbrBack;
        public uint dwContextHelpID;
        public IntPtr dwMenuData;
    }

    [LibraryImport("user32.dll")]
    private static partial IntPtr CreatePopupMenu();

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyMenu(IntPtr hMenu);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetMenuInfo(IntPtr hmenu, ref MENUINFO lpcmi);

    [LibraryImport("user32.dll", EntryPoint = "InsertMenuItemW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool InsertMenuItem(IntPtr hmenu, uint item, [MarshalAs(UnmanagedType.Bool)] bool fByPosition, ref MENUITEMINFO lpmi);

    [LibraryImport("user32.dll", EntryPoint = "SetMenuItemInfoW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetMenuItemInfo(IntPtr hmenu, uint item, [MarshalAs(UnmanagedType.Bool)] bool fByPosition, ref MENUITEMINFO lpmii);

    [LibraryImport("user32.dll")]
    private static partial int TrackPopupMenuEx(IntPtr hMenu, uint uFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}

/// <summary>
/// A <see cref="NativeContextMenu"/> item.
/// </summary>
/// <param name="text">The menu item text, or "-" for a separator.</param>
internal sealed class NativeMenuItem(string text)
{
    /// <summary>
    /// Occurs when the menu item is clicked.
    /// </summary>
    public event EventHandler? Click;

    /// <summary>
    /// Gets the menu item text.
    /// </summary>
    public string Text { get; internal set; } = text;

    /// <summary>
    /// Gets a value indicating whether the menu item is a separator.
    /// </summary>
    public bool IsSeparator { get; } = text == "-";

    /// <summary>
    /// Gets a value indicating whether a check mark is displayed next to the menu item.
    /// </summary>
    public bool Checked { get; init; }

    /// <summary>
    /// Gets the object associated with the menu item.
    /// </summary>
    public object? Tag { get; init; }

    /// <summary>
    /// Raises the <see cref="Click"/> event.
    /// </summary>
    public void PerformClick() =>
        Click?.Invoke(this, EventArgs.Empty);
}
