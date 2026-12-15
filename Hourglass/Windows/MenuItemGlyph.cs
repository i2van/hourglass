using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Hourglass.Windows;

/// <summary>
/// Glyphs used to draw the <see cref="MenuItem.Icon"/>s.
/// </summary>
internal static class MenuItemGlyph
{
    // The window chrome glyphs are designed for this size.
    private const double SystemMenuFontSize = 10;

    // The glyphs are designed for this size, so their thin lines are drawn crisp.
    private const double FontSize = 16;

    // Makes the solid glyphs look the same size as the line ones, keeping their edges on the pixel edges.
    private const double SolidScale = 6.0 / 7;

    private static readonly FontFamily FontFamily = new("Segoe Fluent Icons, Segoe MDL2 Assets");
    private static readonly Typeface Typeface = new(FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

    private static readonly BooleanToVisibilityConverter BooleanToVisibilityConverter = new();

    /// <summary>
    /// Identifies the inherited attached property indicating whether the glyph <see cref="MenuItem.Icon"/>s are
    /// shown.
    /// </summary>
    public static readonly DependencyProperty ShowIconsProperty = DependencyProperty.RegisterAttached(
        "ShowIcons",
        typeof(bool),
        typeof(MenuItemGlyph),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>
    /// Gets a value indicating whether the glyph <see cref="MenuItem.Icon"/>s within the element are shown.
    /// </summary>
    /// <param name="element">An element.</param>
    /// <returns>A value indicating whether the glyph <see cref="MenuItem.Icon"/>s are shown.</returns>
    public static bool GetShowIcons(DependencyObject element) =>
        (bool)element.GetValue(ShowIconsProperty);

    /// <summary>
    /// Sets a value indicating whether the glyph <see cref="MenuItem.Icon"/>s within the element are shown.
    /// </summary>
    /// <param name="element">An element.</param>
    /// <param name="value">A value indicating whether the glyph <see cref="MenuItem.Icon"/>s are shown.</param>
    public static void SetShowIcons(DependencyObject element, bool value) =>
        element.SetValue(ShowIconsProperty, value);

    /// <summary>
    /// Gets a new "New timer" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path NewTimer => Create("\uE710");

    /// <summary>
    /// Gets a new "Start" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Start => CreateSolid(GetGeometry("\uF5B0"));

    /// <summary>
    /// Gets a new "Pause" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Pause => CreateSolid(GetGeometry("\uF8AE"));

    /// <summary>
    /// Gets a new "Resume" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Resume => CreateSolid(GetResumeGeometry());

    /// <summary>
    /// Gets a new "Stop" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Stop => CreateSolid(GetGeometry("\uE73B"));

    /// <summary>
    /// Gets a new "Restart" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Restart => Create("\uE895");

    /// <summary>
    /// Gets a new "Window title" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path WindowTitle => Create("\uE737");

    /// <summary>
    /// Gets a new "Opacity" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Opacity => Create("\uE793");

    /// <summary>
    /// Gets a new "Recent inputs" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path RecentInputs => Create("\uE81C");

    /// <summary>
    /// Gets a new "Saved timers" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path SavedTimers => Create("\uE74E");

    /// <summary>
    /// Gets a new "Theme" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Theme => Create("\uE771");

    /// <summary>
    /// Gets a new "Sound" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Sound => Create("\uE767");


    /// <summary>
    /// Gets a new "Advanced options" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path AdvancedOptions => Create("\uE713");

    /// <summary>
    /// Gets a new "About" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path About => Create("\uE946");

    /// <summary>
    /// Gets a new "Reset iteration" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path ResetIteration => Create("\uE72C");

    /// <summary>
    /// Gets a new "Save report" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path SaveReport => Create("\uE9F9");

    /// <summary>
    /// Gets a new "Open settings file location" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path OpenSettingsFileLocation => Create("\uE838");

    /// <summary>
    /// Gets a new recent input <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path RecentInput => Create("\uE823");

    /// <summary>
    /// Gets a new "Clear recent inputs" and "Clear saved timers" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Clear => Create("\uE74D");

    /// <summary>
    /// Gets a new "Open all saved timers" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path OpenAllSavedTimers => Create("\uF0E2");

    /// <summary>
    /// Gets a new "Manage themes" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path ManageThemes => Create("\uE70F");

    /// <summary>
    /// Gets a new "Cancel" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path Cancel => Create("\uE7A7");

    /// <summary>
    /// Gets a new "Reset position and size" <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static Path ResetPositionAndSize => Create("\uE73F");

    /// <summary>
    /// Gets a new "Restore" window system menu <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static TextBlock Restore => CreateSystemMenu("\uE923");

    /// <summary>
    /// Gets a new "Minimize" window system menu <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static TextBlock Minimize => CreateSystemMenu("\uE921");

    /// <summary>
    /// Gets a new "Maximize" window system menu <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static TextBlock Maximize => CreateSystemMenu("\uE922");

    /// <summary>
    /// Gets a new "Close" window system menu <see cref="MenuItem.Icon"/>.
    /// </summary>
    public static TextBlock Close => CreateSystemMenu("\uE8BB");

    /// <summary>
    /// Returns a <see cref="TextBlock"/> that can be set for the <see cref="MenuItem.Icon"/> of a
    /// <see cref="MenuItem"/> that displays the same window chrome glyph Windows draws for the corresponding window
    /// system menu item.
    /// </summary>
    /// <param name="glyph">A window chrome glyph.</param>
    /// <returns>A <see cref="TextBlock"/> that can be set for the <see cref="MenuItem.Icon"/>.</returns>
    private static TextBlock CreateSystemMenu(string glyph)
    {
        TextBlock textBlock = new()
        {
            Text = glyph,
            FontFamily = FontFamily,
            FontSize = SystemMenuFontSize,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        BindVisibility(textBlock);

        return textBlock;
    }

    /// <summary>
    /// Returns a <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/> of a <see cref="MenuItem"/>
    /// that displays a glyph.
    /// </summary>
    /// <param name="glyph">A glyph.</param>
    /// <returns>A <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/>.</returns>
    private static Path Create(string glyph) =>
        Create(GetGeometry(glyph));

    /// <summary>
    /// Returns a <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/> of a <see cref="MenuItem"/>
    /// that displays a solid glyph <see cref="Geometry"/>, which is scaled down, as it looks bigger and bolder than the
    /// line glyphs of the same size.
    /// </summary>
    /// <param name="geometry">A solid glyph <see cref="Geometry"/>.</param>
    /// <returns>A <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/>.</returns>
    private static Path CreateSolid(Geometry geometry) =>
        Create(new GeometryGroup
        {
            Children = { geometry },
            Transform = new ScaleTransform(SolidScale, SolidScale, FontSize / 2, FontSize / 2)
        });

    /// <summary>
    /// Returns a <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/> of a <see cref="MenuItem"/>
    /// that displays a glyph <see cref="Geometry"/> filled with the <see cref="MenuItem"/> foreground.
    /// </summary>
    /// <param name="geometry">A glyph <see cref="Geometry"/>.</param>
    /// <returns>A <see cref="Path"/> that can be set for the <see cref="MenuItem.Icon"/>.</returns>
    private static Path Create(Geometry geometry)
    {
        Path path = new()
        {
            Data = geometry,
            Width = FontSize,
            Height = FontSize,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        path.SetBinding(Shape.FillProperty, new Binding
        {
            Path = new(TextElement.ForegroundProperty),
            RelativeSource = RelativeSource.Self
        });

        BindVisibility(path);

        return path;
    }

    /// <summary>
    /// Binds the <see cref="UIElement.Visibility"/> of the glyph <see cref="MenuItem.Icon"/> to the inherited
    /// <see cref="ShowIconsProperty"/>, so the icon is collapsed if the icons are not shown.
    /// </summary>
    /// <param name="icon">A glyph <see cref="MenuItem.Icon"/>.</param>
    private static void BindVisibility(FrameworkElement icon) =>
        icon.SetBinding(UIElement.VisibilityProperty, new Binding
        {
            Path = new(ShowIconsProperty),
            RelativeSource = RelativeSource.Self,
            Converter = BooleanToVisibilityConverter
        });

    /// <summary>
    /// Returns the <see cref="Geometry"/> of a glyph.
    /// </summary>
    /// <param name="glyph">A glyph.</param>
    /// <returns>The <see cref="Geometry"/> of the glyph.</returns>
    private static Geometry GetGeometry(string glyph) =>
        new FormattedText(glyph, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface, FontSize, Brushes.Black, 1)
            .BuildGeometry(new());

    /// <summary>
    /// Returns the <see cref="Geometry"/> of a bar followed by a play triangle, like the taskbar "Resume" thumb button
    /// icon.
    /// </summary>
    /// <remarks>
    /// There is no such glyph, so it is composed of the bar of the "Next" glyph (a play triangle followed by a bar)
    /// moved left and the "Play" glyph moved right.
    /// </remarks>
    /// <returns>The <see cref="Geometry"/> of a bar followed by a play triangle.</returns>
    private static Geometry GetResumeGeometry()
    {
        Geometry bar = Geometry.Combine(
            GetGeometry("\uF8AD"),
            new RectangleGeometry(new(9.5 / 12 * FontSize, 0, 2.5 / 12 * FontSize, FontSize)),
            GeometryCombineMode.Intersect,
            new TranslateTransform(-9.75 / 12 * FontSize, 0));

        GeometryGroup play = new()
        {
            Children = { GetGeometry("\uF5B0") },
            Transform = new TranslateTransform(0.75 / 12 * FontSize, 0)
        };

        return new GeometryGroup
        {
            FillRule = FillRule.Nonzero,
            Children = { bar, play }
        };
    }
}