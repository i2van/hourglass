using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Hourglass.Properties;

using Cursor = System.Windows.Forms.Cursor;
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
    private readonly List<IntPtr> _menuItemBitmaps = [];

    /// <summary>
    /// Displays the icons for the notify icon context menu items.
    /// </summary>
    /// <remarks>
    /// The notify icon context menu is a native menu, so the icons are rendered to the bitmaps drawn by Windows with
    /// the menu text color. The bitmaps are recreated every time the menu is displayed, so they follow the system
    /// colors.
    /// </remarks>
    /// <param name="icons">The <see cref="MenuItemGlyph"/> icons for the notify icon context menu items.</param>
    private void SetMenuItemIcons(IReadOnlyDictionary<NativeMenuItem, Path> icons)
    {
        if (icons.Count == 0 || (Settings.Default.HideMenuIcons & MenuIcons.NotificationAreaMenu) != 0)
        {
            return;
        }

        int size = GetMenuItemIconPixelSize();
        SolidColorBrush brush = new(SystemColors.MenuTextColor);

        foreach (KeyValuePair<NativeMenuItem, Path> icon in icons)
        {
            IntPtr bitmap = CreateMenuItemBitmap(icon.Value, brush, size);
            if (bitmap == IntPtr.Zero)
            {
                continue;
            }

            _menuItemBitmaps.Add(bitmap);

            _contextMenu.SetItemBitmap(icon.Key, bitmap);
        }
    }

    /// <summary>
    /// Deletes the bitmaps displayed for the notify icon context menu items.
    /// </summary>
    private void DeleteMenuItemBitmaps()
    {
        foreach (IntPtr bitmap in _menuItemBitmaps)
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

    [LibraryImport("gdi32.dll")]
    private static partial IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER pbmi, uint usage, out IntPtr ppvBits, IntPtr hSection, uint offset);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(IntPtr ho);
}
