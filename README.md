# Hourglass

[![Latest build](https://github.com/i2van/hourglass/workflows/build/badge.svg)](https://github.com/i2van/hourglass/actions)
[![Latest release](https://img.shields.io/github/downloads/i2van/hourglass/total.svg)](https://github.com/i2van/hourglass/releases/latest)
[![License](https://img.shields.io/badge/license-MIT-yellow)](https://opensource.org/licenses/MIT)

This project is the modified [simple countdown timer for Windows](https://github.com/dziemborowicz/hourglass). The changes made to the original **Hourglass** can be found [here](#hourglass-changes). The latest **Hourglass** installer or portable distribution can be downloaded [here](https://github.com/i2van/hourglass/releases/latest).

Visit the [original Hourglass site](https://chris.dziemborowicz.com/apps/hourglass) to learn more. The **Hourglass** FAQ can be found [here](https://github.com/i2van/hourglass/blob/main/FAQ.md).

## Hourglass Command-line Example

```shell
start hourglass -n on -a on -g on -c on -st on -v on -w minimized -i left+title -t "Timer 1" 1h23
```

creates

- a timer lasting 1 hour and 23 minutes: [`1h23`](https://github.com/i2van/hourglass/blob/main/FAQ.md#what-formats-are-supported-when-entering-a-duration-or-date-and-time)
- named **Timer 1**: [`-t`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--title) `"Timer 1"`
- with the notification area icon: [`-n`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--show-in-notification-area) `on`
- with the timer window:
  - which is always on top: [`-a`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--always-on-top) `on`
  - shows the reversed progress bar: [`-g`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--reverse-progress-bar) `on`
  - displays the time in the digital clock format: [`-c`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--digital-clock-time) `on`
  - shows the trigger time: [`-st`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--show-trigger-time) `on`
  - opens all the saved timers on startup: [`-v`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--open-saved-timers) `on`
  - initially minimized: [`-w`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--window-state) `minimized`
  - has the time left and the timer name displayed in the title: [`-i`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--window-title) `left+title`

Run `start hourglass` [`-h`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--help) to display the **Hourglass** [command-line reference](https://github.com/i2van/hourglass/blob/main/Hourglass/Resources/Usage.txt) or click **Hourglass command-line usage** in the **About Hourglass** dialog.

## Prerequisites

- Windows 10 or later, x86, x64 or ARM64.
- No .NET installation is required: **Hourglass** is self-contained.

## Downloads

Every [release](https://github.com/i2van/hourglass/releases/latest) contains the following files, where `<arch>` is `x64`, `x86` or `arm64`. Use `x64` if unsure.

| File                                              | Description                                                                                                                                   |
| ------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| `HourglassInstaller-<arch>-<version>.exe`         | **Hourglass** installer                                                                                                                       |
| `HourglassPortable-<arch>-<version>.7z` or `.zip` | **Hourglass Portable**. Both archives have the same content; `.7z` is smaller                                                                 |
| `ShowCommandLine-<arch>-<version>.7z` or `.zip`   | Apps to [test the timer event app command line](https://github.com/i2van/hourglass/blob/main/FAQ.md#testing-the-timer-event-app-command-line) |

## Hourglass Changes

### Installer

- Adds the **Hourglass** executable path to the [Windows App Paths](https://learn.microsoft.com/en-us/windows/win32/shell/app-registration#using-the-app-paths-subkey), so the **Hourglass** [command line](https://github.com/i2van/hourglass/blob/main/Hourglass/Resources/Usage.txt) is available out of the box:
  - **Run** dialog (`Win+R`): `hourglass -t "Timer 1" 5m`
  - Command Prompt: `start hourglass -t "Timer 1" 5m`
  - PowerShell, with the arguments in single quotes: `start hourglass '-t "Timer 1" 5m'`

### WinGet

**Hourglass** can be managed with [WinGet](https://learn.microsoft.com/en-us/windows/package-manager/winget/):

#### Install

```shell
winget source update
winget install -e --id i2van.hourglass
```

#### Upgrade

```shell
winget source update
winget upgrade i2van.hourglass
```

#### Uninstall

```shell
winget uninstall -e --id i2van.hourglass
```

### Portable

- Keep the DLL files next to `Hourglass.exe`.

### Command-line

- New command [`pause`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+pause)
- New command [`resume`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+resume)
- New option [`--digital-clock-time`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--digital-clock-time), `-c`, `/c`
- New option [`--multi-timers`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--multi-timers), `-mt`, `/mt`
- New option [`--activate-next`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--activate-next), `-an`, `/an`
- New option [`--show-trigger-time`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--show-trigger-time), `-st`, `/st`
- New option [`--pause-after-loop-timer`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--pause-after-loop-timer), `-pl`, `/pl`
- New option [`--start-paused`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--start-paused), `-sp`, `/sp`
- New option [`--start-time`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--start-time) (date-time or time span, e.g., `2h`), `-ss`, `/ss`
- New option [`--order-by-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--order-by-title), `-ot`, `/ot`
- New option [`--minimize-when-expired`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--minimize-when-expired), `-em`, `/em`
- Renamed option `--prompt-on-exit` to [`--prompt-on-close`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--prompt-on-close)
- New option [`--save-timer-on-closing`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--save-timer-on-closing), `-sc`, `/sc`
- New option [`--reset-expired-timer`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--reset-expired-timer), `-rt`, `/rt`
- New option [`--copy-config`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--copy-config), `-cf`, `/cf`
- New option [`--hide-window-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--hide-window-title), `-ht`, `/ht`
- New option [`--hide-from-taskbar`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--hide-from-taskbar), `-hw`, `/hw`
- New option [`--cascade-windows`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--cascade-windows), `-cw`, `/cw`
- New option [`--opacity`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--opacity), `-op`, `/op`

See [command-line usage](https://github.com/i2van/hourglass/blob/main/Hourglass/Resources/Usage.txt) for details.

### UI

- Uses a [Windows Task Dialog](https://learn.microsoft.com/en-us/windows/win32/controls/task-dialogs-overview) instead of a message box.
- The **Command-line usage** dialog can be accessed from the **About** dialog and vice versa.
- The **Command-line usage** dialog supports [incremental search](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-search-in-the-command-line-usage-dialog) with match highlighting: press `/`, `Ctrl`+`F` or `F3` to open the search bar, `Enter`/`F3` and `Shift`+`Enter`/`Shift`+`F3` to navigate matches, `Escape` to close.
- The new **Accent** theme uses the [Windows accent color](https://support.microsoft.com/en-us/windows/personalize-your-colors-in-windows-3290d30f-d064-5cfe-6470-2fe9c6533e37) and updates automatically when the accent color changes. This is the default theme.
- Enables editing of the [timer start time](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-enable-editing-of-the-timer-start-time-instead-of-time-left) instead of time left.
- A [bare unit](https://github.com/i2van/hourglass/blob/main/FAQ.md#what-formats-are-supported-when-entering-a-duration-or-date-and-time) (e.g., `hour`, `day`, `week`) starts a 1-unit timer without a leading number.
- An [offset](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-add-or-subtract-time-from-a-timer) can be added to a timer input (e.g., `5m+3m`) or entered on its own (e.g., `+3m`, `-3m`, `+3m-1m`) to add or subtract time from the running or paused timer.
- An [ISO 8601 date and time](https://github.com/i2van/hourglass/blob/main/FAQ.md#what-formats-are-supported-when-entering-a-duration-or-date-and-time) (e.g., `2030-01-01T14:30:15`) is supported as a timer input.
- The **Advanced options** / **Run app on timer events...** dialog sets an [app to run](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-run-an-app-on-timer-events) on the selected timer events, e.g., to use **Hourglass** as a [Pomodoro timer](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-use-hourglass-as-a-pomodoro-timer).
- The [Jump List](https://learn.microsoft.com/en-us/windows/win32/shell/taskbar-extensions#jump-lists) support (disabled by default, see [FAQ](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-enable-the-hourglass-jump-list)).
- Settings write errors can be [ignored](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-ignore-settings-write-errors) when the settings file is read-only.
- The [thumbnail toolbar](https://learn.microsoft.com/en-us/windows/win32/shell/taskbar-extensions#thumbnail-toolbars) support (enabled by default, see [FAQ](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-disable-the-hourglass-thumbnail-toolbar)).

### Notification Area

- All the timer windows are arranged by the time left. The order is new, expired, paused, running. Timers can be ordered by title first using the [`--order-by-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--order-by-title), `-ot`, `/ot` command-line option or by checking the **Advanced options** / **Order timers by title first, then by time left** timer window context menu option.
- The red circle is shown over the notification area icon if at least one timer is expired.
- The pause sign is shown over the notification area icon if at least one timer is paused.
- The digits from `0` to `9` are the hotkeys for the timer windows in the notification area icon context menu.
- The `Double Click` shows/hides all the timer windows.
- The `Ctrl`+`Click` creates a new timer window.
- The `Shift`+`Click` shows the first timer window.
- The `Shift`+`Middle Click` shows the recently opened timer window.
- The `Middle Click` or `Shift`+`Right Click` opens the timer window options menu.
- The **Pause all** menu command pauses all the running timer windows.
- The **Resume all** menu command resumes all the paused timer windows.
- The **Options** menu command opens the timer window options menu. The shortcut is the `Middle Click` or `Shift`+`Right Click` on the notification area icon.
- **Silent mode** disables notifications for all timer windows. It is not preserved between runs.
- The **Exit** menu command asks for confirmation before closing all the running timer windows if the **Prompt on close** option is set.
- The ⏺⏸⏹⏏🔁 symbols represent the **New**, **Paused**, **Stopped**, **Expired** and **Looped** states.
- The notification area icon context menu items display icons, which can be [hidden](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-hide-the-menu-icons).

### Timer Windows

#### Keyboard Shortcuts

- The `Esc` shortcut minimizes the timer window.
- The `F11` shortcut toggles full-screen mode.
- The `Ctrl`+`N` shortcut creates a new timer window.
- The `F2` shortcut edits the timer window title; holding `Shift` clears the selection.
- The `F4` shortcut edits the timer window time; holding `Shift` clears the selection.
- The `F5` shortcut edits the timer window time's minutes; holding `Shift` clears the selection.
- The `F6` shortcut edits the timer window time's seconds; holding `Shift` clears the selection.
- The `F7` shortcut edits the timer window time's hours; holding `Shift` clears the selection.

#### Context Menu

- All the timer window commands are available in the timer window context menu.
- The shortcuts are displayed in the timer window context menu.
- The timer window context menu items display icons, which can be [hidden](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-hide-the-menu-icons).
- The **Window title** submenu is available directly from the timer window context menu. The **Hide** option hides the timer window title bar without changing the timer window title itself. The command-line option is [`--hide-window-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--hide-window-title), `-ht`, `/ht`. The **Original input** option shows the [original timer input](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-change-what-is-displayed-in-the-timer-window-title) in the timer window title. The command-line option is [`--window-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--window-title) `input`, `-i`, `/i`. The **Trigger time** option shows the [trigger time](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-change-what-is-displayed-in-the-timer-window-title), reflecting all the timer changes, in the timer window title. The command-line option is [`--window-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--window-title) `trigger`, `-i`, `/i`. Both can be combined with the timer title, e.g., `input+title`, `title+trigger`.
- The **Opacity** submenu sets the whole timer window opacity. The command-line option is [`--opacity`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--opacity), `-op`, `/op`.
- The **Reset position and size** menu command sets the timer window default position and size.
- The **Restore**, **Minimize** and **Maximize** timer window commands are always present in the timer window context menu.
- The **Advanced options** / **Display time in the digital clock format** timer window context menu option toggles the digital clock format for the displayed time. The command-line option is [`--digital-clock-time`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--digital-clock-time), `-c`, `/c`.
- The **Advanced options** / **Show trigger time** timer window context menu option shows the trigger time in the timer window and in the notification area context menu. The command-line option is [`--show-trigger-time`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--show-trigger-time), `-st`, `/st`.
- The **Advanced options** / **Show iteration** timer window context menu option shows the timer iteration after the timer title, e.g., `My title × 2`, in the timer window title, tooltip and context menus. The command-line option is [`--show-iteration`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--show-iteration), `-si`, `/si`.
- The **Advanced options** / **Activate next window when minimized or closed** timer window context menu option enables the next timer window activation when the current timer window is minimized or closed. The command-line option is [`--activate-next`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--activate-next), `-an`, `/an`.
- The **Advanced options** / **Cascade new timer windows** timer window context menu option opens each new timer window slightly offset from the most recently opened one, so that the timer windows do not overlap completely. The command-line option is [`--cascade-windows`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--cascade-windows), `-cw`, `/cw`.
- The **Advanced options** / **Reset expired timer when clicked** timer window context menu option resets the expired timer when the timer window is clicked, including its timer and title text fields, so the timer is no longer marked as expired in the timer window, in the taskbar and in the notification area. The command-line option is [`--reset-expired-timer`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--reset-expired-timer), `-rt`, `/rt`.
- The **Advanced options** / **Order timers by title first, then by time left** timer window context menu option orders the timers by title first, then by time left. The command-line option is [`--order-by-title`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--order-by-title), `-ot`, `/ot`.
- The **Advanced options** / **Save timer on closing** timer window context menu option saves the timer when its window closes. The command-line option is [`--save-timer-on-closing`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--save-timer-on-closing), `-sc`, `/sc`.
- The **Advanced options** / **Save timers report...** timer window context menu command saves a report of all timers to a CSV file, e.g., `Hourglass-20261025T164051.csv`, in the [settings file location](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-find-the-hourglass-settings) by default.
- The **Advanced options** / **Open settings file location** timer window context menu command opens the [settings file location](https://github.com/i2van/hourglass/blob/main/FAQ.md#how-do-i-find-the-hourglass-settings) in Windows Explorer.
- The **Pause all** timer window context menu command pauses all the running timers. The command-line command is [`pause`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+pause).
- The **Resume all** timer window context menu command resumes all the paused timers. The command-line command is [`resume`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+resume).
- The **Pause after each loop** timer window context menu command pauses the loop timer when it expires. The command-line option is [`--pause-after-loop-timer`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--pause-after-loop-timer), `-pl`, `/pl`.
- The **Hide from taskbar** timer window context menu option hides the timer window from the taskbar. It is available only when the **Show in notification area** option is checked. The command-line option is [`--hide-from-taskbar`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--hide-from-taskbar), `-hw`, `/hw`.
- The **Minimize when expired** timer window context menu command minimizes the timer window when the timer expires. The command-line option is [`--minimize-when-expired`](https://github.com/search?type=code&q=repo%3Ai2van%2Fhourglass+path%3AHourglass%2FResources%2FUsage.txt+--minimize-when-expired), `-em`, `/em`.

#### Other

- All the timer windows are arranged by the time left. The order of the timer windows is new, expired, paused, running.
- The minimum timer window size is limited only by Windows.
- The timer tooltip is shown if the timer window size is too small.
- The progress bar changes direction to vertical when the height is more than the width and vice versa.
- When the timer window is minimized or closed, the next visible non-minimized timer window is activated.
- The until-date timer is controlled the same way as the countdown timer.
- The time left is now used for editing instead of the original launch time.
- The timer window pops up on the current virtual desktop.
- A double-click on the progress border toggles full screen.
- The sound file can be placed in the `%LOCALAPPDATA%\Hourglass`, `%LOCALAPPDATA%\Hourglass\Sounds`, `%APPDATA%\Hourglass` or `%APPDATA%\Hourglass\Sounds` directories. It can be a symbolic link created by the `mklink` system command.
- The included [NAudio](https://github.com/naudio/NAudio) player can be [enabled](https://github.com/i2van/hourglass/blob/main/FAQ.md#what-should-i-do-if-there-is-no-notification-sound) for playing sounds on Windows with no [Windows Media Player](https://en.wikipedia.org/wiki/Windows_Media_Player) installed.
- The `.aif`, `.aiff` and `.ogg` sound file formats are supported.

### Misc

- **Hourglass** is built deterministically using [GitHub Actions](https://github.com/i2van/hourglass/actions).
