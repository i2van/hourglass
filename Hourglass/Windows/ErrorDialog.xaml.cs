// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ErrorDialog.xaml.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

using Hourglass.Extensions;

using Clipboard = System.Windows.Forms.Clipboard;

namespace Hourglass.Windows;

// ReSharper disable MismatchedFileName

/// <summary>
/// A window that displays an error.
/// </summary>
public sealed partial class ErrorDialog
{
    /// <summary>
    /// The maximum length of the new issue URL, as longer URLs are rejected by GitHub.
    /// </summary>
    private const int MaxIssueUrlLength = 8000;

    /// <summary>
    /// The maximum length of the new issue title.
    /// </summary>
    private const int MaxIssueTitleLength = 256;

    /// <summary>
    /// The number of times to retry copying the text to the clipboard, which may be opened by another app.
    /// </summary>
    private const int ClipboardRetryTimes = 20;

    /// <summary>
    /// The delay between the attempts to copy the text to the clipboard, in milliseconds.
    /// </summary>
    private const int ClipboardRetryDelayMilliseconds = 100;

    /// <summary>
    /// The <see cref="Window.SizeToContent"/> value suspended while the window is maximized, if any.
    /// </summary>
    private SizeToContent? _sizeToContentBeforeMaximize;

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorDialog"/> class.
    /// </summary>
    public ErrorDialog()
    {
        InitializeComponent();
        InitializeResources();
        UpdateMaxSize();
    }

    /// <summary>
    /// Opens the window and returns only when the window is closed.
    /// </summary>
    /// <param name="title">The title for the error dialog.</param>
    /// <param name="message">The error message to show. (Optional.)</param>
    /// <param name="details">Details of the error, such as a call stack. (Optional.)</param>
    public void ShowDialog(string title, string? message = null, string? details = null)
    {
        Application.Current.ClearJumpList();

        TitleTextBlock.Text = title;

        MessageTextBox.Text = message ?? string.Empty;
        MessageBorder.Visibility = string.IsNullOrWhiteSpace(message).ToVisibilityReversed();

        DetailsTextBox.Text = details ?? string.Empty;
        ShowDetailsButton.IsEnabled = !string.IsNullOrWhiteSpace(details);

        ShowDialog();
    }

    /// <inheritdoc />
    protected override void OnSourceInitialized(EventArgs e)
    {
        this.ShowHelpButton(Urls.ErrorLogsHelp);
        this.EnableMaximize();
        this.RemoveDisabledSystemMenuItems();

        HwndSource.FromHwnd(new WindowInteropHelper(this).Handle)?.AddHook(WindowProc);

        base.OnSourceInitialized(e);
    }

    private static IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        // The system maximizes the window without the maximize button over the taskbar.
        switch (msg)
        {
            case NativeMethods.WM_GETMINMAXINFO:
                WindowExtensions.SetMaximizedBoundsToWorkArea(hwnd, lParam, hideFrame: true);
                break;

            case NativeMethods.WM_WINDOWPOSCHANGING:
                WindowExtensions.SetMaximizedPositionToWorkArea(hwnd, lParam);
                break;
        }

        return IntPtr.Zero;
    }

    /// <inheritdoc />
    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        Rect workArea = this.GetWorkArea();

        // The content limits are updated for the monitor the window is shown on.
        UpdateMaxSize();
        UpdateLayout();

        // The window starts larger than the size fitted to the content, within the limits, and can be resized down to the
        // fitted height and the width that keeps the links and buttons visible.
        ButtonGrid.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double buttonsWidth = ButtonGrid.DesiredSize.Width;
        ButtonGrid.InvalidateMeasure();

        // The fitted width may be narrower than the buttons, as the content is limited to a part of the work area.
        MinWidth = Math.Min(workArea.Width, ActualWidth - RootGrid.ActualWidth + buttonsWidth);
        MinHeight = Math.Min(workArea.Height, ActualHeight);

        double width = Math.Min(workArea.Width, Math.Max(MinWidth, Math.Min(1.4 * ActualWidth, Math.Max(ActualWidth, 0.75 * workArea.Width))));
        double height = Math.Min(workArea.Height, Math.Min(1.7 * ActualHeight, Math.Max(ActualHeight, 0.75 * workArea.Height)));

        SizeToContent = SizeToContent.Manual;
        Width = width;
        Height = height;
        Left = workArea.Left + (workArea.Width - width) / 2;
        Top = workArea.Top + (workArea.Height - height) / 2;
    }

    /// <inheritdoc />
    protected override void OnStateChanged(EventArgs e)
    {
        if (WindowState == WindowState.Normal && _sizeToContentBeforeMaximize is { } sizeToContent)
        {
            _sizeToContentBeforeMaximize = null;
            SizeToContent = sizeToContent;
        }

        UpdateMaxSize();

        if (WindowState == WindowState.Normal)
        {
            // The restored window may be sized to the content, which may have changed while the window was maximized.
            Dispatcher.InvokeAsync(KeepInWorkArea, DispatcherPriority.Loaded);
        }

        base.OnStateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnLocationChanged(EventArgs e)
    {
        // The content limits depend on the work area of the monitor the window is moved to.
        if (IsLoaded)
        {
            UpdateMaxSize();
        }

        base.OnLocationChanged(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        // The window sized to the content keeps its size when maximized, so the sizing is suspended before the window
        // is maximized.
        if (e.Property == WindowStateProperty &&
            e.NewValue is WindowState.Maximized &&
            SizeToContent != SizeToContent.Manual)
        {
            _sizeToContentBeforeMaximize = SizeToContent;
            SizeToContent = SizeToContent.Manual;
        }

        base.OnPropertyChanged(e);

        // The window stops sizing to the content once the user resizes it.
        if (e.Property == SizeToContentProperty && IsInitialized)
        {
            UpdateMaxSize();
        }
    }

    /// <summary>
    /// Initializes localized resources.
    /// </summary>
    private void InitializeResources()
    {
        Title = Properties.Resources.ErrorDialogTitle;
        TitleTextBlock.Text = Properties.Resources.ErrorDialogDefaultMessageText;
        ShowDetailsButton.Content = Properties.Resources.ErrorDialogShowDetailsButtonContent;
        CloseButton.Content = Properties.Resources.ErrorDialogCloseButtonContent;
    }

    /// <summary>
    /// Updates the maximum sizes of the window content, which limit the window sized to the content and are lifted to
    /// fill the window resized by the user or maximized.
    /// </summary>
    /// <remarks>
    /// The maximum width is set on the content rather than on the window, as the window maximum size limits the
    /// resized and maximized window too.
    /// </remarks>
    private void UpdateMaxSize()
    {
        Rect workArea = this.GetWorkArea();
        double maxHeight = 0.75 * workArea.Height;
        bool detailsVisible = DetailsBorder.Visibility == Visibility.Visible;

        // The details fill the rest of the window if visible, otherwise the message does.
        MessageRow.Height = detailsVisible ? GridLength.Auto : new(1, GridUnitType.Star);
        DetailsRow.Height = detailsVisible ? new(1, GridUnitType.Star) : GridLength.Auto;

        TitleTextBlock.MaxHeight = maxHeight * 0.1;

        if (WindowState == WindowState.Maximized || SizeToContent == SizeToContent.Manual)
        {
            RootGrid.MaxWidth = double.PositiveInfinity;
            MessageTextBox.MaxHeight = detailsVisible ? maxHeight * 0.15 : double.PositiveInfinity;
            DetailsTextBox.MaxHeight = double.PositiveInfinity;
        }
        else
        {
            RootGrid.MaxWidth = 0.75 * workArea.Width;
            MessageTextBox.MaxHeight = maxHeight * 0.15;
            DetailsTextBox.MaxHeight = maxHeight * 0.75;
        }
    }

    /// <summary>
    /// Moves the window into the work area if it extends beyond it.
    /// </summary>
    private void KeepInWorkArea()
    {
        if (WindowState != WindowState.Normal)
        {
            return;
        }

        Rect workArea = this.GetWorkArea();

        Left = Math.Max(workArea.Left, Math.Min(Left, workArea.Right - ActualWidth));
        Top = Math.Max(workArea.Top, Math.Min(Top, workArea.Bottom - ActualHeight));
    }

    /// <summary>
    /// Centers the window in the work area.
    /// </summary>
    private void CenterInWorkArea()
    {
        Rect workArea = this.GetWorkArea();

        Left = workArea.Left + (workArea.Width - ActualWidth) / 2;
        Top = workArea.Top + (workArea.Height - ActualHeight) / 2;
    }

    /// <summary>
    /// Invoked when the <see cref="ShowDetailsButton"/> is clicked.
    /// </summary>
    /// <param name="sender">The <see cref="ShowDetailsButton"/>.</param>
    /// <param name="e">The event data.</param>
    private void ShowDetailsButtonClick(object sender, RoutedEventArgs e)
    {
        if (DetailsBorder.Visibility != Visibility.Visible)
        {
            DetailsBorder.Visibility = Visibility.Visible;
            ShowDetailsButton.IsEnabled = false;
            UpdateMaxSize();
            CloseButton.Focus();

            if (WindowState != WindowState.Normal)
            {
                return;
            }

            // Fit the window to the content with the details once, so it is not sized to the content when maximized
            // by the system.
            SizeToContent = SizeToContent.WidthAndHeight;

            Dispatcher.InvokeAsync(delegate
            {
                SizeToContent = SizeToContent.Manual;
                CenterInWorkArea();
            }, DispatcherPriority.Loaded);
        }
    }

    /// <summary>
    /// Invoked when the copy to clipboard link is clicked.
    /// </summary>
    /// <param name="sender">The hyperlink.</param>
    /// <param name="e">The event data.</param>
    private void CopyToClipboardButtonClick(object sender, RoutedEventArgs e)
    {
        TrySetClipboardText(string.Join(Environment.NewLine + Environment.NewLine,
            new[] { TitleTextBlock.Text, MessageTextBox.Text, DetailsTextBox.Text }
                .Where(static s => !string.IsNullOrWhiteSpace(s))));
    }

    /// <summary>
    /// Invoked when the report bug link is clicked.
    /// </summary>
    /// <param name="sender">The hyperlink.</param>
    /// <param name="e">The event data.</param>
    private void ReportBugButtonClick(object sender, RoutedEventArgs e)
    {
        string title = Truncate(TitleTextBlock.Text, MaxIssueTitleLength);

        string text = string.Join(Environment.NewLine + Environment.NewLine,
            new[] { MessageTextBox.Text, DetailsTextBox.Text }
                .Where(static s => !string.IsNullOrWhiteSpace(s))
                .Select(PathExtensions.RemoveDirectories));

        string environment = Issue.BodyHeader;

        try
        {
            if (GetIssueUrl(text) is not { } url)
            {
                // The text too long for the URL is truncated, and the full text is copied to the clipboard to be pasted
                // into the issue instead.
                string note = TrySetClipboardText(GetCodeBlock(text))
                    ? "The error text is truncated. Replace it with the full text copied to the clipboard."
                    : "The error text is truncated.";

                url = GetTruncatedIssueUrl(note) ?? Urls.NewIssue.ToString();
            }

            new Uri(url).Navigate();
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            // Ignore.
        }

        string? GetIssueUrl(string issueText, string? note = null)
        {
            string body = environment;

            if (issueText.Length > 0)
            {
                body += $"""


                    {GetCodeBlock(issueText)}
                    """;
            }

            if (note is not null)
            {
                body += $"""


                    {note}
                    """;
            }

            // The escaped body is not shorter than the body, which cannot be escaped if it is too long.
            if (body.Length > MaxIssueUrlLength)
            {
                return null;
            }

            string issueUrl = Issue.GetUrl(title, body);

            return issueUrl.Length <= MaxIssueUrlLength ? issueUrl : null;
        }

        // Returns the URL with the longest start of the text that fits.
        string? GetTruncatedIssueUrl(string note)
        {
            string? issueUrl = null;
            int low = 0;
            int high = Math.Min(text.Length, MaxIssueUrlLength);

            while (low <= high)
            {
                int length = low + (high - low) / 2;

                if (GetIssueUrl($"{Truncate(text, length)}…", note) is { } candidate)
                {
                    issueUrl = candidate;
                    low = length + 1;
                }
                else
                {
                    high = length - 1;
                }
            }

            return issueUrl;
        }

        static string GetCodeBlock(string text) => $"""
            ```text
            {text}
            ```
            """;
    }

    /// <summary>
    /// Returns the start of the text, which does not end with a high surrogate.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="length">The maximum length of the returned text.</param>
    /// <returns>The start of the text.</returns>
    private static string Truncate(string text, int length)
    {
        if (text.Length <= length)
        {
            return text;
        }

        if (length > 0 && char.IsHighSurrogate(text[length - 1]))
        {
            length--;
        }

        return text.Substring(0, length);
    }

    /// <summary>
    /// Copies the text to the clipboard, retrying while the clipboard is opened by another app.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> if the text is copied, or <see langword="false"/> otherwise.</returns>
    private static bool TrySetClipboardText(string text)
    {
        try
        {
            Clipboard.SetDataObject(text, copy: true, retryTimes: ClipboardRetryTimes, retryDelay: ClipboardRetryDelayMilliseconds);
            return true;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return false;
        }
    }
}
