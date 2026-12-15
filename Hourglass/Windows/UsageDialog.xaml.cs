// --------------------------------------------------------------------------------------------------------------------
// <copyright file="UsageDialog.xaml.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Navigation;

using Hourglass.Extensions;
using Hourglass.Managers;

namespace Hourglass.Windows;

// ReSharper disable MismatchedFileName

/// <summary>
/// A window that displays command-line usage.
/// </summary>
public sealed partial class UsageDialog
{
    // The height-to-width ratio of the AboutDialog window (522 x 618.6).
    private const double HeightToWidthRatio = 618.6 / 522;

    private static UsageDialog? _instance;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsageDialog"/> class.
    /// </summary>
    public UsageDialog()
    {
        InitializeComponent();
        InitializeMaxSize();
    }

    /// <summary>
    /// Gets or sets an optional error message to be displayed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Initializes the <see cref="Window.MaxWidth"/> and <see cref="Window.MaxHeight"/> properties.
    /// </summary>
    private void InitializeMaxSize()
    {
        MaxWidth = 0.75 * SystemParameters.WorkArea.Width;
        MaxHeight = 0.75 * SystemParameters.WorkArea.Height;
    }

    /// <summary>
    /// Measures the window keeping the same aspect ratio as the <see cref="AboutDialog"/>.
    /// </summary>
    /// <param name="availableSize">The available size that this element can give to child elements.</param>
    /// <returns>The size that this element determines it needs during layout.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        Size size = base.MeasureOverride(availableSize);

        double maxHeight = size.Width * HeightToWidthRatio;

        return size.Height > maxHeight
            ? base.MeasureOverride(new(availableSize.Width, maxHeight))
            : size;
    }

    public static void ShowOrActivate(string? errorMessage = null)
    {
        if (_instance is not null)
        {
            _instance.ErrorMessage = errorMessage;
            _instance.UpdateMessage();
            _instance.Activate();
            return;
        }

        _instance = new()
        {
            ErrorMessage = errorMessage
        };

        try
        {
            if (Application.Current?.Dispatcher is null)
            {
                _instance.ShowDialog();
            }
            else
            {
                _instance.Show();
            }
        }
        catch (Exception ex)
        {
            // Might be thrown when running non-elevated Hourglass instance receives request from the elevated Hourglass instance.
            MessageBox.Show(ex.Message, Properties.Resources.AppName, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UsageDialogClosed(object sender, EventArgs e)
    {
        _instance = null;
    }

    /// <inheritdoc />
    protected override void OnSourceInitialized(EventArgs e)
    {
        this.ShowHelpButton(Urls.Usage);
        this.RemoveDisabledSystemMenuItems();
        DialogZOrderManager.Instance.Register(this);

        base.OnSourceInitialized(e);
    }

    /// <inheritdoc />
    protected override void OnActivated(EventArgs e)
    {
        Application.Current.ClearJumpList();

        base.OnActivated(e);
    }

    /// <summary>
    /// Invoked when the window is laid out, rendered, and ready for interaction.
    /// </summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    private void WindowLoaded(object sender, RoutedEventArgs e)
    {
        UpdateMessage();

        _ = new UsageDialogSearchBehavior(this, UsageTextBox, SearchBar, SearchTextBox, MatchCountTextBlock);

        Activate();
    }

    /// <summary>
    /// Displays the <see cref="ErrorMessage"/>, or the default message if there is none.
    /// </summary>
    private void UpdateMessage()
    {
        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            MessageTextBlock.Background = new SolidColorBrush(Color.FromRgb(199, 80, 80));
            MessageTextBlock.Text = ErrorMessage;
        }
        else
        {
            MessageTextBlock.Background = Brushes.Gray;
            MessageTextBlock.Text = Properties.Resources.UsageDialogDefaultMessageText;
        }
    }

    /// <summary>
    /// Invoked when the "About Hourglass" hyperlink is clicked.
    /// </summary>
    /// <param name="sender">The "About Hourglass" hyperlink.</param>
    /// <param name="e">The event data.</param>
    private void AboutHourglassHyperlinkClick(object sender, RoutedEventArgs e)
    {
        AboutDialog.ShowOrActivate();
    }

    /// <summary>
    /// Invoked when the close button is clicked.
    /// </summary>
    /// <param name="sender">The close button.</param>
    /// <param name="e">The event data.</param>
    private void CloseButtonClick(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void HyperlinkRequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        e.Uri.Navigate();
    }
}