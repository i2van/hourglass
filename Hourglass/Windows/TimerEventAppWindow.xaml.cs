using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

using Hourglass.Extensions;
using Hourglass.Managers;
using Hourglass.Properties;
using Hourglass.Serialization;

namespace Hourglass.Windows;

// ReSharper disable MismatchedFileName

/// <summary>
/// A window that selects the app to run on the timer events.
/// </summary>
public sealed partial class TimerEventAppWindow
{
    /// <summary>
    /// The widely used placeholders shown in the placeholders menu.
    /// </summary>
    /// <remarks>
    /// The access keys are unique within the menu. <c>A</c> is used by the all placeholders menu item.
    /// </remarks>
    private static readonly PlaceholderInfo[] Placeholders =
    [
        new(TimerReport.EventPropertyName, 'E', Properties.Resources.TimerEventAppWindowPlaceholderEventDescription),
        new(TimerReport.EventTimePropertyName, 'V', Properties.Resources.TimerEventAppWindowPlaceholderEventTimeDescription),
        new(nameof(TimerOptionsInfo.Title), 'T', Properties.Resources.TimerEventAppWindowPlaceholderTitleDescription),
        new(nameof(TimerInfo.State), 'S', Properties.Resources.TimerEventAppWindowPlaceholderStateDescription),
        new(nameof(TimerReport.Entry.Status), 'U', Properties.Resources.TimerEventAppWindowPlaceholderStatusDescription),
        new(nameof(TimerInfo.StartTime), 'R', Properties.Resources.TimerEventAppWindowPlaceholderStartTimeDescription),
        new(nameof(TimerInfo.EndTime), 'D', Properties.Resources.TimerEventAppWindowPlaceholderEndTimeDescription),
        new(nameof(TimerInfo.TimeLeft), 'L', Properties.Resources.TimerEventAppWindowPlaceholderTimeLeftDescription),
        new(nameof(TimerInfo.TimeElapsed), 'P', Properties.Resources.TimerEventAppWindowPlaceholderTimeElapsedDescription),
        new(nameof(TimerInfo.TotalTime), 'O', Properties.Resources.TimerEventAppWindowPlaceholderTotalTimeDescription),
        new(nameof(TimerInfo.Iteration), 'I', Properties.Resources.TimerEventAppWindowPlaceholderIterationDescription),
        new(TimerEventAppArguments.JsonPlaceholderName, 'J', Properties.Resources.TimerEventAppWindowPlaceholderJsonDescription)
    ];

    /// <summary>
    /// A placeholder shown in the placeholders menu.
    /// </summary>
    /// <param name="Name">The placeholder name.</param>
    /// <param name="AccessKey">The menu item access key. It must be a letter of the <paramref name="Name"/>.</param>
    /// <param name="Description">The placeholder description.</param>
    private readonly record struct PlaceholderInfo(string Name, char AccessKey, string Description)
    {
        /// <summary>
        /// Gets the menu item header with the <see cref="AccessKey"/> marked.
        /// </summary>
        public string Header { get; } =
            $"{{{Name.Insert(Name.IndexOf(AccessKey.ToString(), StringComparison.OrdinalIgnoreCase), "_")}}}";
    }

    /// <summary>
    /// The instance of the <see cref="TimerEventAppWindow"/> that is showing, or null if there is no instance showing.
    /// </summary>
    private static TimerEventAppWindow? _instance;

    /// <summary>
    /// The app selection dialog that is shown, or <see langword="null"/> if the dialog is not shown.
    /// </summary>
    private NonBlockingOpenFileDialog? _browseDialog;

    /// <summary>
    /// A value indicating whether the window is closed.
    /// </summary>
    private bool _closed;

    /// <summary>
    /// The hidden events combo box item, which is always selected, so the combo box shows its content, i.e., the
    /// selected events, and reports it to the assistive technologies.
    /// </summary>
    private readonly ComboBoxItem _eventsSummaryItem = new()
    {
        Visibility = Visibility.Collapsed
    };

    /// <summary>
    /// The check box of the first visible events combo box item, which selects or clears all the <see
    /// cref="_eventCheckBoxes"/>.
    /// </summary>
    private readonly CheckBox _allEventsCheckBox;

    /// <summary>
    /// The check boxes of the events combo box items in the <see cref="TimerEventAppManager.Events"/> order, where
    /// each check box content is the event name.
    /// </summary>
    private readonly CheckBox[] _eventCheckBoxes;

    /// <summary>
    /// A value indicating whether the event check boxes are being updated programmatically, so their checked state
    /// changes are not handled.
    /// </summary>
    private bool _updatingEvents;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerEventAppWindow"/> class.
    /// </summary>
    public TimerEventAppWindow()
    {
        InitializeComponent();

        Settings settings = Settings.Default;

        PathTextBox.Text = settings.TimerEventAppPath;
        ArgumentsTextBox.Text = settings.TimerEventAppArguments;
        PausedCheckBox.IsChecked = settings.TimerEventAppPaused;
        SilentCheckBox.IsChecked = settings.TimerEventAppSilent;

        IReadOnlyList<string> events = TimerEventAppManager.ParseEvents(settings.TimerEventAppEvents);

        EventsComboBox.Items.Add(_eventsSummaryItem);

        _allEventsCheckBox = AddEventsComboBoxItem(
            Properties.Resources.TimerEventAppWindowAllEventsText, isChecked: false, AllEventsCheckBoxCheckedChanged,
            hasOnlyButton: false);
        _eventCheckBoxes =
        [
            .. TimerEventAppManager.Events.Select(e =>
                AddEventsComboBoxItem(e, events.Contains(e), EventCheckBoxCheckedChanged, hasOnlyButton: true))
        ];

        UpdateEvents();

        EventsComboBox.SelectedItem = _eventsSummaryItem;

        UpdateClearButton(ClearPathButton, PathTextBox);
        UpdateClearButton(ClearArgumentsButton, ArgumentsTextBox);

        // The arguments might be edited manually in the settings file, so they are validated as soon as shown.
        ShowMessage(TimerEventAppArguments.Validate(ArgumentsTextBox.Text));
    }

    /// <summary>
    /// Shows or activates the <see cref="TimerEventAppWindow"/>. Call this method instead of the constructor to
    /// prevent multiple instances of the window.
    /// </summary>
    public static void ShowOrActivate()
    {
        if (_instance is null)
        {
            _instance = new();
            _instance.Show();
        }
        else
        {
            _instance.Activate();
        }
    }

    /// <summary>
    /// Updates the pause check box of the shown <see cref="TimerEventAppWindow"/>, if any, from the <see
    /// cref="Settings.TimerEventAppPaused"/>, so accepting the window does not revert the setting changed elsewhere.
    /// </summary>
    public static void UpdatePaused()
    {
        _instance?.PausedCheckBox.IsChecked = Settings.Default.TimerEventAppPaused;
    }

    /// <inheritdoc />
    protected override void OnSourceInitialized(EventArgs e)
    {
        this.ShowHelpButton(Urls.TimerEventAppHelp);
        this.EnableMaximize();
        this.RemoveDisabledSystemMenuItems();
        DialogZOrderManager.Instance.Register(this);

        HwndSource.FromHwnd(new WindowInteropHelper(this).Handle)?.AddHook(WindowProc);

        base.OnSourceInitialized(e);
    }

    private static IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        // The window height is fixed, so the window is maximized horizontally only.
        if (msg == NativeMethods.WM_GETMINMAXINFO)
        {
            WindowExtensions.SetMaximizedBoundsToWorkArea(hwnd, lParam, horizontalOnly: true);
        }

        return IntPtr.Zero;
    }

    /// <inheritdoc />
    protected override void OnActivated(EventArgs e)
    {
        Application.Current.ClearJumpList();

        base.OnActivated(e);
    }

    private void ShowMessage(string? errorMessage = null)
    {
        if (errorMessage is not null)
        {
            MessagePanel.Background = new SolidColorBrush(Color.FromRgb(199, 80, 80));
            MessageTextBlock.Text = errorMessage;
        }
        else
        {
            MessagePanel.Background = Brushes.Gray;
            MessageTextBlock.Text = Properties.Resources.TimerEventAppWindowDefaultMessageText;
        }
    }

    private void PathTextBoxTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateClearButton(ClearPathButton, PathTextBox);
        ShowMessage();
    }

    private void ClearPathButtonClick(object sender, RoutedEventArgs e) =>
        ClearTextBox(PathTextBox);

    private void ArgumentsTextBoxTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateClearButton(ClearArgumentsButton, ArgumentsTextBox);
        ShowMessage();
    }

    private void ClearArgumentsButtonClick(object sender, RoutedEventArgs e) =>
        ClearTextBox(ArgumentsTextBox);

    private void PausedCheckBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        EditPanel.IsEnabled = PausedCheckBox.IsChecked != true;

        if (!EditPanel.IsEnabled)
        {
            _browseDialog?.Close();
        }
    }

    /// <summary>
    /// Shows the <paramref name="clearButton"/> only if the <paramref name="textBox"/> has text to clear.
    /// </summary>
    /// <remarks>
    /// The visibility is used instead of <see cref="UIElement.IsEnabled"/>, so the button is shown disabled while the
    /// edit panel is disabled.
    /// </remarks>
    /// <param name="clearButton">The clear <see cref="Button"/>.</param>
    /// <param name="textBox">The <see cref="TextBox"/> cleared by the <paramref name="clearButton"/>.</param>
    private static void UpdateClearButton(Button clearButton, TextBox textBox)
    {
        clearButton.Visibility = textBox.Text.Length > 0 ? Visibility.Visible : Visibility.Hidden;
    }

    /// <summary>
    /// Clears the <paramref name="textBox"/> text and focuses it.
    /// </summary>
    /// <param name="textBox">A <see cref="TextBox"/>.</param>
    private static void ClearTextBox(TextBox textBox)
    {
        // The text is replaced instead of cleared, so the clearing can be undone.
        textBox.SelectAll();
        textBox.SelectedText = string.Empty;
        textBox.Focus();
    }

    /// <summary>
    /// Adds the events combo box item with a check box, which is toggled instead of selected, so the drop-down stays
    /// open.
    /// </summary>
    /// <param name="name">The item name.</param>
    /// <param name="isChecked">A value indicating whether the item is checked.</param>
    /// <param name="checkedChanged">The handler of the check box checked state changes, which are made with the mouse,
    /// the keyboard or the assistive technologies.</param>
    /// <param name="hasOnlyButton">A value indicating whether the item has the button, shown when the item is
    /// highlighted, which selects only this event.</param>
    /// <returns>The item check box.</returns>
    private CheckBox AddEventsComboBoxItem(string name, bool isChecked, RoutedEventHandler checkedChanged, bool hasOnlyButton)
    {
        CheckBox checkBox = new()
        {
            Content = name,
            IsChecked = isChecked,
            Focusable = false,
            IsHitTestVisible = false,
            // Decreases the default check box offset from the combo box left border by about 30%, e.g., 6 to 4 pixels.
            Margin = new(-2, 0, 0, 0)
        };

        checkBox.Checked += checkedChanged;
        checkBox.Unchecked += checkedChanged;

        StackPanel content = new() { Orientation = Orientation.Horizontal };
        content.Children.Add(checkBox);

        // The button is hidden instead of collapsed, so the drop-down width does not change when it is shown.
        Button? onlyButton = null;

        if (hasOnlyButton)
        {
            onlyButton = new()
            {
                Content = Properties.Resources.TimerEventAppWindowOnlyEventText,
                Style = (Style)FindResource("EventOnlyButtonStyle")
            };

            onlyButton.Click += delegate { SelectOnlyEvent(checkBox); };

            content.Children.Add(onlyButton);
        }

        ComboBoxItem item = new()
        {
            Content = content,
            Tag = checkBox
        };

        AutomationProperties.SetName(item, name);

        // The highlighted item foreground, e.g., of a contrast theme, is applied to the check box text.
        checkBox.SetBinding(ForegroundProperty, new Binding(nameof(Foreground)) { Source = item });

        // The item, which is focused instead of the check box, reports the check box state to the assistive technologies.
        UpdateEventsComboBoxItemStatus(item, checkBox);

        RoutedEventHandler updateStatus = delegate { UpdateEventsComboBoxItemStatus(item, checkBox); };

        checkBox.Checked += updateStatus;
        checkBox.Unchecked += updateStatus;
        checkBox.Indeterminate += updateStatus;

        item.PreviewMouseLeftButtonUp += (_, e) =>
        {
            // The button handles its own click.
            if (onlyButton?.IsMouseOver == true)
            {
                return;
            }

            e.Handled = true;
            ToggleEvent(checkBox);
        };

        EventsComboBox.Items.Add(item);

        return checkBox;
    }

    /// <summary>
    /// Updates the events combo box <paramref name="item"/> status reported to the assistive technologies, i.e., the
    /// <paramref name="checkBox"/> checked state.
    /// </summary>
    /// <param name="item">The events combo box item.</param>
    /// <param name="checkBox">The item check box.</param>
    private static void UpdateEventsComboBoxItemStatus(ComboBoxItem item, CheckBox checkBox)
    {
        string status = checkBox.IsChecked switch
        {
            true => Properties.Resources.TimerEventAppWindowEventCheckedStatus,
            false => Properties.Resources.TimerEventAppWindowEventUncheckedStatus,
            null => Properties.Resources.TimerEventAppWindowEventPartiallyCheckedStatus
        };

        string oldStatus = AutomationProperties.GetItemStatus(item);

        if (status == oldStatus)
        {
            return;
        }

        AutomationProperties.SetItemStatus(item, status);

        if (AutomationPeer.ListenerExists(AutomationEvents.PropertyChanged) &&
            UIElementAutomationPeer.FromElement(item) is { } peer)
        {
            peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.ItemStatusProperty, oldStatus, status);
        }
    }

    /// <summary>
    /// Toggles the event <paramref name="checkBox"/>. The indeterminate <see cref="_allEventsCheckBox"/> is checked.
    /// </summary>
    /// <param name="checkBox">The event check box.</param>
    private static void ToggleEvent(CheckBox checkBox)
    {
        checkBox.IsChecked = checkBox.IsChecked != true;
    }

    /// <summary>
    /// Selects only the event of the <paramref name="checkBox"/> and clears the other events.
    /// </summary>
    /// <param name="checkBox">The event check box.</param>
    private void SelectOnlyEvent(CheckBox checkBox) =>
        SelectEvents(eventCheckBox => ReferenceEquals(eventCheckBox, checkBox));

    /// <summary>
    /// Selects the events, which check boxes match the <paramref name="isSelected"/>, and clears the other events.
    /// </summary>
    /// <param name="isSelected">A value indicating whether the event of the check box is selected.</param>
    private void SelectEvents(Predicate<CheckBox> isSelected)
    {
        _updatingEvents = true;

        try
        {
            foreach (CheckBox eventCheckBox in _eventCheckBoxes)
            {
                eventCheckBox.IsChecked = isSelected(eventCheckBox);
            }
        }
        finally
        {
            _updatingEvents = false;
        }

        UpdateEvents();
    }

    private void ResetEventsButtonClick(object sender, RoutedEventArgs e)
    {
        IReadOnlyList<string> defaultEvents = TimerEventAppManager.DefaultEvents;

        SelectEvents(checkBox => defaultEvents.Contains((string)checkBox.Content));
        EventsComboBox.Focus();
    }

    private void AllEventsCheckBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        if (_updatingEvents)
        {
            return;
        }

        // The assistive technologies toggle the indeterminate check box, i.e., some of the events are selected, to
        // unchecked, so it selects all the events as with the mouse or the keyboard.
        bool someSelected = _eventCheckBoxes.Any(static c => c.IsChecked == true) &&
                            !_eventCheckBoxes.All(static c => c.IsChecked == true);
        bool isChecked = _allEventsCheckBox.IsChecked == true || someSelected;

        SelectEvents(_ => isChecked);
    }

    private void EventCheckBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        if (!_updatingEvents)
        {
            UpdateEvents();
        }
    }

    /// <summary>
    /// Returns the selected event names in the <see cref="TimerEventAppManager.Events"/> order.
    /// </summary>
    /// <returns>The selected event names.</returns>
    private IEnumerable<string> GetSelectedEvents() =>
        _eventCheckBoxes
            .Where(static checkBox => checkBox.IsChecked == true)
            .Select(static checkBox => (string)checkBox.Content);

    /// <summary>
    /// Updates the <see cref="_allEventsCheckBox"/> and the selected events shown by the combo box, which are <c>All</c>
    /// if all or none of the events are selected, as both mean all events.
    /// </summary>
    private void UpdateEvents()
    {
        string[] selectedEvents = [.. GetSelectedEvents()];

        bool allSelected = selectedEvents.Length == _eventCheckBoxes.Length;
        bool noneSelected = selectedEvents.Length == 0;

        _updatingEvents = true;

        try
        {
            _allEventsCheckBox.IsChecked = allSelected ? true : noneSelected ? false : null;
        }
        finally
        {
            _updatingEvents = false;
        }

        _eventsSummaryItem.Content = allSelected || noneSelected
            ? Properties.Resources.TimerEventAppWindowAllEventsText
            : string.Join(", ", selectedEvents);

        // The visibility is used instead of IsEnabled, so the button is shown disabled while the edit panel is disabled.
        ResetEventsButton.Visibility = selectedEvents.SequenceEqual(TimerEventAppManager.DefaultEvents)
            ? Visibility.Hidden
            : Visibility.Visible;
    }

    private void EventsComboBoxDropDownOpened(object sender, EventArgs e)
    {
        // None of the events selected means all the events, so they are shown selected.
        if (_eventCheckBoxes.All(static c => c.IsChecked != true))
        {
            SelectEvents(static _ => true);
        }
    }

    private void EventsComboBoxPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (!EventsComboBox.IsDropDownOpen)
        {
            return;
        }

        if (e.Key == Key.Tab && (Keyboard.Modifiers & ~ModifierKeys.Shift) == ModifierKeys.None)
        {
            // Tab moves the keyboard focus without the highlight, so it moves the highlight, the Only button and the
            // keyboard focus like the arrow keys do.
            e.Handled = true;

            EventsComboBox.RaiseEvent(new KeyEventArgs(e.KeyboardDevice, e.InputSource, e.Timestamp,
                (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift ? Key.Up : Key.Down)
            {
                RoutedEvent = Keyboard.KeyDownEvent
            });

            return;
        }

        bool isOnlyKey = (e.Key == Key.System ? e.SystemKey : e.Key) == Key.O;

        if (e.Key != Key.Space && !isOnlyKey)
        {
            return;
        }

        // Holding the key applies it to the item once.
        e.Handled = true;

        if (e.IsRepeat ||
            EventsComboBox.Items.OfType<ComboBoxItem>().FirstOrDefault(static item => item.IsHighlighted)?.Tag is not CheckBox checkBox)
        {
            return;
        }

        if (!isOnlyKey)
        {
            ToggleEvent(checkBox);
        }
        else if (!ReferenceEquals(checkBox, _allEventsCheckBox))
        {
            SelectOnlyEvent(checkBox);
        }
    }

    private void EventsComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // The items are toggled instead of selected, so the selection made with the keyboard, e.g., Enter, is reverted.
        if (!ReferenceEquals(EventsComboBox.SelectedItem, _eventsSummaryItem))
        {
            EventsComboBox.SelectedItem = _eventsSummaryItem;
        }
    }

    private void PlaceholdersButtonClick(object sender, RoutedEventArgs e)
    {
        System.Windows.Controls.ContextMenu menu = new()
        {
            PlacementTarget = PlaceholdersButton,
            Placement = PlacementMode.Bottom
        };

        // The menu is not a logical child of the window, so it does not inherit the window text formatting mode.
        TextOptions.SetTextFormattingMode(menu, TextFormattingMode.Display);

        foreach (PlaceholderInfo placeholder in Placeholders)
        {
            MenuItem menuItem = new()
            {
                Header = placeholder.Header,
                InputGestureText = placeholder.Description
            };

            menuItem.Click += delegate { InsertPlaceholder(placeholder.Name); };
            menu.Items.Add(menuItem);
        }

        MenuItem allPlaceholdersMenuItem = new()
        {
            Header = Properties.Resources.TimerEventAppWindowAllPlaceholdersMenuItem
        };

        allPlaceholdersMenuItem.Click += static delegate { Urls.TimerEventAppPlaceholdersHelp.Navigate(); };

        menu.Items.Add(new Separator());
        menu.Items.Add(allPlaceholdersMenuItem);

        // The button is shown pushed while the menu is open. The button ignores the click closing the menu until the click
        // is processed, so the menu is not reopened.
        PlaceholdersButton.IsChecked = true;
        PlaceholdersButton.IsHitTestVisible = false;
        menu.Closed += delegate
        {
            PlaceholdersButton.IsChecked = false;
            Dispatcher.BeginInvoke(DispatcherPriority.Input, () => PlaceholdersButton.IsHitTestVisible = true);
        };

        menu.IsOpen = true;
    }

    /// <summary>
    /// Replaces the selected arguments text with the placeholder and moves the caret after it.
    /// </summary>
    /// <param name="name">The placeholder name.</param>
    private void InsertPlaceholder(string name)
    {
        string placeholder = $"{{{name}}}";
        int start = ArgumentsTextBox.SelectionStart;

        ArgumentsTextBox.SelectedText = placeholder;
        ArgumentsTextBox.Select(start + placeholder.Length, 0);
        ArgumentsTextBox.Focus();
    }

    /// <summary>
    /// Returns the one-based browse dialog filter index (programs, scripts or all files) matching the <paramref
    /// name="path"/> extension.
    /// </summary>
    /// <param name="path">The application path.</param>
    /// <returns>The one-based browse dialog filter index.</returns>
    private static int GetBrowseDialogFilterIndex(string? path) =>
        Path.GetExtension(path)?.ToLowerInvariant() switch
        {
            null or "" or ".exe" or ".com" => 1,
            ".bat" or ".cmd" => 2,
            _ => 3
        };

    private async void BrowseButtonClick(object sender, RoutedEventArgs e)
    {
        if (_browseDialog is not null)
        {
            _browseDialog.Activate();
            return;
        }

        string? fullPath = PathExtensions.GetAppFullPath(PathTextBox.Text);

        NonBlockingOpenFileDialog browseDialog = new()
        {
            Title = Properties.Resources.TimerEventAppWindowBrowseDialogTitle,
            Filter = Properties.Resources.TimerEventAppWindowBrowseDialogFilter,
            FilterIndex = GetBrowseDialogFilterIndex(fullPath),
            FileName = fullPath is null ? null : Path.GetFileName(fullPath),
            InitialDirectory = fullPath is null
                ? AssemblyExtensions.GetExecutableDirectoryName()
                : Path.GetDirectoryName(fullPath)
        };

        _browseDialog = browseDialog;

        try
        {
            string? path = await browseDialog.ShowAsync(this);

            if (path is not null && !_closed && EditPanel.IsEnabled)
            {
                PathTextBox.Text = PathExtensions.ToAppRelativePath(path);
            }
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            // Ignore.
        }
        finally
        {
            _browseDialog = null;
        }
    }

    private void WindowLoaded(object sender, RoutedEventArgs e)
    {
        // The initial size fits the content, so it is the minimum size. The content is then stretched with the window
        // horizontally, while the height stays fixed.
        MinWidth = ActualWidth;
        MinHeight = ActualHeight;
        MaxHeight = ActualHeight;
        Width = ActualWidth;
        Height = ActualHeight;
        SizeToContent = SizeToContent.Manual;
        RootPanel.Width = double.NaN;

        // The startup location is calculated before the window is sized to the content, so the window is centered here.
        this.CenterOnScreen();
    }

    private void OkButtonClick(object sender, RoutedEventArgs e)
    {
        string path = PathTextBox.Text;
        string arguments = ArgumentsTextBox.Text;
        bool paused = PausedCheckBox.IsChecked == true;

        // The paused app settings cannot be edited, so they are saved as is to allow pausing, e.g., a missing app.
        if (!paused && !Validate())
        {
            return;
        }

        Settings settings = Settings.Default;

        settings.TimerEventAppPath = PathExtensions.ToAppRelativePath(path);
        settings.TimerEventAppArguments = arguments;
        settings.TimerEventAppPaused = paused;
        settings.TimerEventAppSilent = SilentCheckBox.IsChecked == true;
        settings.TimerEventAppEvents = TimerEventAppManager.FormatEvents(GetSelectedEvents());

        AppManager.Instance.Persist();

        Close();

        bool Validate()
        {
            if (!string.IsNullOrWhiteSpace(path) && PathExtensions.GetAppFullPath(path) is null)
            {
                ShowMessage(Properties.Resources.TimerEventAppWindowAppNotFoundText);
                PathTextBox.Focus();
                PathTextBox.SelectAll();
                return false;
            }

            string? argumentsError = TimerEventAppArguments.Validate(arguments);

            if (argumentsError is not null)
            {
                ShowMessage(argumentsError);
                ArgumentsTextBox.Focus();
                return false;
            }

            return true;
        }
    }

    private void CancelButtonClick(object sender, RoutedEventArgs e) =>
        Close();

    private void WindowClosed(object sender, EventArgs e)
    {
        _closed = true;

        _browseDialog?.Close();

#pragma warning disable S2696
        _instance = null;
#pragma warning restore S2696
    }
}
