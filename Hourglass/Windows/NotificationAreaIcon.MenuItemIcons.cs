using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Hourglass.Properties;

using Cursor = System.Windows.Forms.Cursor;
using MenuItem = System.Windows.Forms.MenuItem;
using SystemInformation = System.Windows.Forms.SystemInformation;

namespace Hourglass.Windows;

/// <summary>
/// Displays the <see cref="MenuItemGlyph"/> icons for the notify icon context menu items.
/// </summary>
public partial class NotificationAreaIcon
{
    /// <summary>
    /// The size of the icon in device-independent pixels at 96 DPI.
    /// </summary>
    private const double MenuItemIconSize = 16;

    /// <summary>
    /// The <c>MIIM_BITMAP</c> flag indicating that the <see cref="MENUITEMINFO.hbmpItem"/> member is set.
    /// </summary>
    private const uint MIIM_BITMAP = 0x00000080;

    /// <summary>
    /// The <c>MIM_STYLE</c> flag indicating that the <see cref="MENUINFO.dwStyle"/> member is set.
    /// </summary>
    private const uint MIM_STYLE = 0x00000010;

    /// <summary>
    /// The <c>MNS_CHECKORBMP</c> style that makes the check mark and the bitmap share the same space.
    /// </summary>
    private const uint MNS_CHECKORBMP = 0x04000000;

    /// <summary>
    /// The <c>BI_RGB</c> uncompressed bitmap format.
    /// </summary>
    private const uint BI_RGB = 0;

    /// <summary>
    /// The <c>DIB_RGB_COLORS</c> flag indicating that the bitmap colors are literal RGB values.
    /// </summary>
    private const uint DIB_RGB_COLORS = 0;

    /// <summary>
    /// The bitmaps displayed for the notify icon context menu items.
    /// </summary>
    private readonly Dictionary<MenuItem, IntPtr> _menuItemBitmaps = [];

    /// <summary>
    /// Displays the icons for the notify icon context menu items.
    /// </summary>
    /// <remarks>
    /// The notify icon context menu is a native menu, so the icons are rendered to the bitmaps drawn by Windows with
    /// the menu text color. The bitmaps are recreated every time the menu is displayed, so they follow the system
    /// colors.
    /// </remarks>
    /// <param name="icons">The <see cref="MenuItemGlyph"/> icons for the notify icon context menu items.</param>
    private void SetMenuItemIcons(IReadOnlyDictionary<MenuItem, Path> icons)
    {
        if (icons.Count == 0 || (Settings.Default.HideMenuIcons & MenuIcons.NotificationAreaMenu) != 0)
        {
            return;
        }

        // Creates the native menu items, if not created yet.
        IntPtr menu = _notifyIcon.ContextMenu.Handle;

        MENUINFO menuInfo = new()
        {
            cbSize = (uint)Marshal.SizeOf<MENUINFO>(),
            fMask = MIM_STYLE
        };

        if (GetMenuInfo(menu, ref menuInfo))
        {
            menuInfo.dwStyle |= MNS_CHECKORBMP;
            SetMenuInfo(menu, ref menuInfo);
        }

        int size = GetMenuItemIconPixelSize();
        SolidColorBrush brush = new(SystemColors.MenuTextColor);

        foreach (KeyValuePair<MenuItem, Path> icon in icons)
        {
            IntPtr bitmap = CreateMenuItemBitmap(icon.Value, brush, size);
            if (bitmap == IntPtr.Zero)
            {
                continue;
            }

            _menuItemBitmaps.Add(icon.Key, bitmap);

            SetMenuItemBitmap(menu, icon.Key, bitmap);
        }
    }

    /// <summary>
    /// Displays the icon for the notify icon context menu item again.
    /// </summary>
    /// <remarks>
    /// The menu item loses the icon whenever the <see cref="MenuItem.Text"/> changes, as the native menu item is
    /// updated.
    /// </remarks>
    /// <param name="menuItem">A notify icon context menu item.</param>
    private void RestoreMenuItemIcon(MenuItem menuItem)
    {
        if (_menuItemBitmaps.TryGetValue(menuItem, out IntPtr bitmap))
        {
            SetMenuItemBitmap(_notifyIcon.ContextMenu.Handle, menuItem, bitmap);
        }
    }

    /// <summary>
    /// Sets the bitmap displayed for the native menu item.
    /// </summary>
    /// <param name="menu">The native menu handle.</param>
    /// <param name="menuItem">A menu item.</param>
    /// <param name="bitmap">A bitmap handle.</param>
    private static void SetMenuItemBitmap(IntPtr menu, MenuItem menuItem, IntPtr bitmap)
    {
        MENUITEMINFO menuItemInfo = new()
        {
            cbSize = (uint)Marshal.SizeOf<MENUITEMINFO>(),
            fMask = MIIM_BITMAP,
            hbmpItem = bitmap
        };

        SetMenuItemInfo(menu, (uint)menuItem.Index, true, ref menuItemInfo);
    }

    /// <summary>
    /// Deletes the bitmaps displayed for the notify icon context menu items.
    /// </summary>
    private void DeleteMenuItemBitmaps()
    {
        foreach (IntPtr bitmap in _menuItemBitmaps.Values)
        {
            DeleteObject(bitmap);
        }

        _menuItemBitmaps.Clear();
    }

    /// <summary>
    /// Returns the size of the notify icon context menu item icon in pixels.
    /// </summary>
    /// <remarks>
    /// The notify icon context menu is displayed at the cursor position and is scaled for the DPI of that monitor, so
    /// the small icon size for the monitor DPI is used rather than for the system DPI.
    /// </remarks>
    /// <returns>The size of the notify icon context menu item icon in pixels.</returns>
    private static int GetMenuItemIconPixelSize()
    {
        System.Drawing.Point position = Cursor.Position;
        POINT point = new() { x = position.X, y = position.Y };

        try
        {
            IntPtr monitor = NativeMethods.MonitorFromPoint(point, 0x00000002 /* MONITOR_DEFAULTTONEAREST */);
            if (NativeMethods.GetDpiForMonitor(monitor, 0 /* MDT_EFFECTIVE_DPI */, out uint dpi, out _) == 0)
            {
                int size = NativeMethods.GetSystemMetricsForDpi(49 /* SM_CXSMICON */, dpi);
                if (size > 0)
                {
                    return size;
                }
            }
        }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException)
        {
            // The monitor DPI is not available before Windows 10, version 1607.
        }

        return SystemInformation.SmallIconSize.Width;
    }

    /// <summary>
    /// Returns a premultiplied alpha bitmap of a <see cref="MenuItemGlyph"/> icon.
    /// </summary>
    /// <remarks>
    /// The icon geometry is drawn directly to a <see cref="DrawingVisual"/>, as rendering an element tree with the
    /// <see cref="RenderTargetBitmap"/> keeps the memory every time the menu is displayed.
    /// </remarks>
    /// <param name="icon">A <see cref="MenuItemGlyph"/> icon.</param>
    /// <param name="brush">The <see cref="Brush"/> the icon is drawn with.</param>
    /// <param name="size">The bitmap size in pixels.</param>
    /// <returns>The bitmap handle, or <see cref="IntPtr.Zero"/> if the bitmap cannot be created.</returns>
    private static IntPtr CreateMenuItemBitmap(Path icon, Brush brush, int size)
    {
        DrawingVisual drawingVisual = new();
        using (DrawingContext drawingContext = drawingVisual.RenderOpen())
        {
            // Centers the icon as the menu item icon is centered.
            drawingContext.PushTransform(new TranslateTransform(
                (MenuItemIconSize - icon.Width) / 2,
                (MenuItemIconSize - icon.Height) / 2));
            drawingContext.DrawGeometry(brush, null, icon.Data);
        }

        double dpi = 96 * size / MenuItemIconSize;

        RenderTargetBitmap renderTargetBitmap = new(size, size, dpi, dpi, PixelFormats.Pbgra32);
        renderTargetBitmap.Render(drawingVisual);

        int stride = size * 4;
        byte[] pixels = new byte[stride * size];
        renderTargetBitmap.CopyPixels(pixels, stride, 0);

        BITMAPINFOHEADER bitmapInfoHeader = new()
        {
            biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
            biWidth = size,
            // Top-down bitmap, as the pixels are copied row by row from the top.
            biHeight = -size,
            biPlanes = 1,
            biBitCount = 32,
            biCompression = BI_RGB
        };

        IntPtr bitmap = CreateDIBSection(IntPtr.Zero, ref bitmapInfoHeader, DIB_RGB_COLORS, out IntPtr bits, IntPtr.Zero, 0);
        if (bitmap != IntPtr.Zero)
        {
            Marshal.Copy(pixels, 0, bits, pixels.Length);
        }

        return bitmap;
    }

    /// <summary>
    /// Contains information about a menu item.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct MENUITEMINFO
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
        public IntPtr dwTypeData;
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

    /// <summary>
    /// Contains information about the dimensions and color format of a device-independent bitmap.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }

    [DllImport("user32.dll", EntryPoint = "SetMenuItemInfoW", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetMenuItemInfo(IntPtr hmenu, uint item, [MarshalAs(UnmanagedType.Bool)] bool fByPosition, ref MENUITEMINFO lpmii);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMenuInfo(IntPtr hmenu, ref MENUINFO lpcmi);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetMenuInfo(IntPtr hmenu, ref MENUINFO lpcmi);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    private static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER pbmi, uint usage, out IntPtr ppvBits, IntPtr hSection, uint offset);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeleteObject(IntPtr ho);
}
