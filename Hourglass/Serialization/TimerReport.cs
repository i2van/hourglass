using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

using Hourglass.Parsing;
using Hourglass.Properties;
using Hourglass.Timing;

namespace Hourglass.Serialization;

/// <summary>
/// Creates the timers report in the <see href="https://www.rfc-editor.org/rfc/rfc4180">RFC 4180</see> CSV format, or
/// the timer report in the JSON format.
/// </summary>
public static class TimerReport
{
    /// <summary>
    /// The timers report file extension.
    /// </summary>
    public const string FileExtension = ".csv";

    /// <summary>
    /// The name of the JSON property containing the timer event name.
    /// </summary>
    public const string EventPropertyName = "Event";

    /// <summary>
    /// The name of the JSON property containing the timer event time.
    /// </summary>
    public const string EventTimePropertyName = "EventTime";

    private const string FieldSeparator = ",";
    private const string LineBreak = "\r\n";
    private const string Quote = "\"";
    private const string EscapedQuote = "\"\"";
    private const string Yes = "Yes";
    private const string No = "No";

    // ISO 8601 extended format local time without time zone and fraction of a second.
    private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss";

    // ISO 8601 basic format local time without time zone, since colons are not allowed in file names.
    private const string FileNameDateTimeFormat = "yyyyMMdd'T'HHmmss";

    private static readonly char[] CharsRequiringQuotes = [',', '"', '\r', '\n'];

    private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    /// <summary>
    /// The timer to report.
    /// </summary>
    /// <param name="TimerInfo">The timer snapshot.</param>
    /// <param name="Status">The timer status as shown in the app.</param>
    /// <param name="ThemeName">The timer theme name, or <see langword="null"/> if the theme is missing.</param>
    /// <param name="IsDarkTheme">A value indicating whether the timer theme is dark, or <see langword="null"/> if the
    /// theme is missing.</param>
    public sealed record Entry(TimerInfo TimerInfo, string Status, string? ThemeName = null, bool? IsDarkTheme = null)
    {
        /// <summary>
        /// Returns an <see cref="Entry"/> for the specified <see cref="Timer"/>.
        /// </summary>
        /// <param name="timer">A <see cref="Timer"/>.</param>
        /// <returns>An <see cref="Entry"/> for the specified <see cref="Timer"/>.</returns>
        public static Entry FromTimer(Timer timer) =>
            new(timer.ToTimerInfo(), timer.ToString(), timer.Options.Theme?.Name, timer.Options.Theme?.IsDark);
    }

    private sealed record Column(string Name, Func<Entry, object?> GetValue);

    private static readonly Column[] Columns =
    [
        new(nameof(TimerOptionsInfo.Title), static e => e.TimerInfo.Options?.Title),
        new(nameof(Entry.Status), static e => e.Status),
        new(nameof(TimerInfo.State), static e => e.TimerInfo.State),
        new(nameof(TimerInfo.StartTime), static e => e.TimerInfo.StartTime),
        new(nameof(TimerInfo.EndTime), static e => e.TimerInfo.EndTime),
        new(nameof(TimerInfo.TimeElapsed), static e => e.TimerInfo.TimeElapsed),
        new(nameof(TimerInfo.TimeLeft), static e => e.TimerInfo.TimeLeft),
        new(nameof(TimerInfo.TotalTime), static e => e.TimerInfo.TotalTime),
        new(nameof(TimerInfo.TimeExpired), static e => e.TimerInfo.TimeExpired),
        new(nameof(TimerInfo.TimerStart), static e => e.TimerInfo.TimerStart?.TimerStartToken),
        new($"{nameof(TimerInfo.TimerStart)}{nameof(TimerStartToken.OriginalInput)}", static e => e.TimerInfo.TimerStart?.TimerStartToken?.OriginalInput),
        new($"{nameof(TimerInfo.TimerStart)}{nameof(TimerStartInfo.Title)}", static e => e.TimerInfo.TimerStart?.Title),
        new(nameof(TimerInfo.Iteration), static e => e.TimerInfo.Iteration),
        new(nameof(TimerOptionsInfo.AlwaysOnTop), static e => e.TimerInfo.Options?.AlwaysOnTop),
        new(nameof(TimerOptionsInfo.PromptOnExit), static e => e.TimerInfo.Options?.PromptOnExit),
        new(nameof(TimerOptionsInfo.ShowProgressInTaskbar), static e => e.TimerInfo.Options?.ShowProgressInTaskbar),
        new(nameof(TimerOptionsInfo.DoNotKeepComputerAwake), static e => e.TimerInfo.Options?.DoNotKeepComputerAwake),
        new(nameof(TimerOptionsInfo.ReverseProgressBar), static e => e.TimerInfo.Options?.ReverseProgressBar),
        new(nameof(TimerOptionsInfo.DigitalClockTime), static e => e.TimerInfo.Options?.DigitalClockTime),
        new(nameof(TimerOptionsInfo.ShowTimeElapsed), static e => e.TimerInfo.Options?.ShowTimeElapsed),
        new(nameof(TimerOptionsInfo.ShowTriggerTime), static e => e.TimerInfo.Options?.ShowTriggerTime),
        new(nameof(TimerOptionsInfo.ShowIteration), static e => e.TimerInfo.Options?.ShowIteration),
        new(nameof(TimerOptionsInfo.ResetExpiredTimer), static e => e.TimerInfo.Options?.ResetExpiredTimer),
        new(nameof(TimerOptionsInfo.LoopTimer), static e => e.TimerInfo.Options?.LoopTimer),
        new(nameof(TimerOptionsInfo.PauseBeforeLoopTimer), static e => e.TimerInfo.Options?.PauseBeforeLoopTimer),
        new(nameof(TimerOptionsInfo.StartPaused), static e => e.TimerInfo.Options?.StartPaused),
        new(nameof(TimerOptionsInfo.PopUpWhenExpired), static e => e.TimerInfo.Options?.PopUpWhenExpired),
        new(nameof(TimerOptionsInfo.CloseWhenExpired), static e => e.TimerInfo.Options?.CloseWhenExpired),
        new(nameof(TimerOptionsInfo.MinimizeWhenExpired), static e => e.TimerInfo.Options?.MinimizeWhenExpired),
        new(nameof(TimerOptionsInfo.ShutDownWhenExpired), static e => e.TimerInfo.Options?.ShutDownWhenExpired),
        new(nameof(TimerOptionsInfo.ThemeIdentifier), static e => e.TimerInfo.Options?.ThemeIdentifier),
        new(nameof(Entry.ThemeName), static e => e.ThemeName),
        new(nameof(Entry.IsDarkTheme), static e => e.IsDarkTheme),
        new(nameof(TimerOptionsInfo.SoundIdentifier), static e => e.TimerInfo.Options?.SoundIdentifier),
        new(nameof(TimerOptionsInfo.LoopSound), static e => e.TimerInfo.Options?.LoopSound),
        new(nameof(TimerOptionsInfo.WindowTitleMode), static e => e.TimerInfo.Options?.WindowTitleMode),
        new(nameof(TimerOptionsInfo.HideWindowTitleBar), static e => e.TimerInfo.Options?.HideWindowTitleBar),
        new(nameof(TimerOptionsInfo.Opacity), static e => e.TimerInfo.Options?.Opacity),
        new($"{nameof(WindowSizeInfo.RestoreBounds)}{nameof(Rect.X)}", static e => e.TimerInfo.Options?.WindowSize?.RestoreBounds.X),
        new($"{nameof(WindowSizeInfo.RestoreBounds)}{nameof(Rect.Y)}", static e => e.TimerInfo.Options?.WindowSize?.RestoreBounds.Y),
        new($"{nameof(WindowSizeInfo.RestoreBounds)}{nameof(Rect.Width)}", static e => e.TimerInfo.Options?.WindowSize?.RestoreBounds.Width),
        new($"{nameof(WindowSizeInfo.RestoreBounds)}{nameof(Rect.Height)}", static e => e.TimerInfo.Options?.WindowSize?.RestoreBounds.Height),
        new(nameof(WindowSizeInfo.WindowState), static e => e.TimerInfo.Options?.WindowSize?.WindowState),
        new(nameof(WindowSizeInfo.RestoreWindowState), static e => e.TimerInfo.Options?.WindowSize?.RestoreWindowState),
        new(nameof(WindowSizeInfo.IsFullScreen), static e => e.TimerInfo.Options?.WindowSize?.IsFullScreen),
        new(nameof(TimerOptionsInfo.LockInterface), static e => e.TimerInfo.Options?.LockInterface)
    ];

    private static readonly Dictionary<string, Column> ColumnsByName =
        Columns.ToDictionary(static column => column.Name, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Returns the default timers report file name without the extension, e.g., <c>Hourglass-20261025T164051</c>.
    /// </summary>
    /// <param name="time">The local time.</param>
    /// <returns>The default timers report file name without the extension.</returns>
    public static string GetDefaultFileName(DateTime time) =>
        $"{Resources.AppName}-{time.ToString(FileNameDateTimeFormat, CultureInfo.InvariantCulture)}";

    /// <summary>
    /// Saves the timers report to the file as UTF-8 without the byte order mark.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <param name="entries">The timers.</param>
    public static void Save(string path, IEnumerable<Entry> entries) =>
        File.WriteAllText(path, ToCsv(entries), Utf8WithoutBom);

    /// <summary>
    /// Returns the timers report: the header record followed by the record for each timer, where each record ends
    /// with CRLF and has the same number of fields.
    /// </summary>
    /// <param name="entries">The timers.</param>
    /// <returns>The timers report.</returns>
    public static string ToCsv(IEnumerable<Entry> entries)
    {
        StringBuilder csv = new();

        AppendRecord(csv, Columns.Select(static column => column.Name));

        foreach (Entry entry in entries)
        {
            AppendRecord(csv, Columns.Select(column => Format(column.GetValue(entry))));
        }

        return csv.ToString();
    }

    /// <summary>
    /// Returns the field enclosed in double quotes with each double quote doubled if the field contains a comma,
    /// double quote, CR or LF, or the field as is otherwise.
    /// </summary>
    /// <param name="field">The field.</param>
    /// <returns>The escaped field, or an empty string if <paramref name="field"/> is <see langword="null"/>.</returns>
    public static string EscapeField(string? field) =>
        field is null || field.IndexOfAny(CharsRequiringQuotes) < 0
            ? field ?? string.Empty
            : $"{Quote}{field.Replace(Quote, EscapedQuote)}{Quote}";

    /// <summary>
    /// Returns the timer as a compact JSON object: the <c>Event</c> and <c>EventTime</c> properties followed by the
    /// property for each timers report field.
    /// </summary>
    /// <param name="eventName">The timer event name, e.g., <c>Expired</c>.</param>
    /// <param name="eventTime">The local time of the timer event.</param>
    /// <param name="entry">The timer.</param>
    /// <returns>The timer as a JSON object.</returns>
    public static string ToJson(string eventName, DateTime eventTime, Entry entry)
    {
        StringBuilder json = new("{");

        AppendJsonProperty(json, EventPropertyName, eventName);
        json.Append(',');
        AppendJsonProperty(json, EventTimePropertyName, eventTime);

        foreach (Column column in Columns)
        {
            json.Append(',');
            AppendJsonProperty(json, column.Name, column.GetValue(entry));
        }

        return json.Append('}').ToString();
    }

    /// <summary>
    /// Gets the timers report field value.
    /// </summary>
    /// <param name="name">The case-insensitive field name, e.g., <c>Title</c>.</param>
    /// <param name="entry">The timer.</param>
    /// <param name="value">The field value, or <see langword="null"/> if the value is missing or the field is unknown.
    /// </param>
    /// <returns><see langword="true"/> if the field is known, or <see langword="false"/> otherwise.</returns>
    public static bool TryGetFieldValue(string name, Entry entry, out object? value)
    {
        if (ColumnsByName.TryGetValue(name, out Column? column))
        {
            value = column.GetValue(entry);
            return true;
        }

        value = null;
        return false;
    }

    private static void AppendRecord(StringBuilder csv, IEnumerable<string?> fields) =>
        csv.Append(string.Join(FieldSeparator, fields.Select(EscapeField))).Append(LineBreak);

    private static void AppendJsonProperty(StringBuilder json, string name, object? value)
    {
        AppendJsonString(json, name);
        json.Append(':');

        switch (value)
        {
            case bool flag:
                json.Append(flag ? "true" : "false");
                break;

            case sbyte or byte or short or ushort or int or uint or long or ulong or double or decimal:
                json.Append(Format(value) ?? "null");
                break;

            default:
                string? text = Format(value);

                if (text is null)
                {
                    json.Append("null");
                }
                else
                {
                    AppendJsonString(json, text);
                }

                break;
        }
    }

    /// <summary>
    /// Appends the JSON string. Besides the characters JSON requires to escape, the characters special to the
    /// command processor are escaped too, so the JSON can be safely passed via the command line to batch files. Double
    /// quotes are escaped as <c>\u0022</c>, so only the string delimiters are double quotes and the command processor
    /// quoting stays balanced. Non-ASCII characters are escaped as well, so the JSON survives the conversion to the ANSI
    /// code page by the apps that read the command line as ANSI.
    /// </summary>
    /// <param name="json">The JSON.</param>
    /// <param name="value">The string.</param>
    private static void AppendJsonString(StringBuilder json, string value)
    {
        json.Append('"');

        foreach (char c in value)
        {
            switch (c)
            {
                case '\\': json.Append(@"\\");  break;
                case '\b': json.Append(@"\b");  break;
                case '\f': json.Append(@"\f");  break;
                case '\n': json.Append(@"\n");  break;
                case '\r': json.Append(@"\r");  break;
                case '\t': json.Append(@"\t");  break;
                case < ' ' or > '~' or '"' or '&' or '|' or '<' or '>' or '^' or '%' or '!':
                    json.Append(@"\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    break;
                default:
                    json.Append(c);
                    break;
            }
        }

        json.Append('"');
    }

    /// <summary>
    /// Returns the timers report field value formatted with the invariant culture: Yes/No values as <c>Yes</c> or
    /// <c>No</c>, dates and times as local <c>yyyy-MM-ddTHH:mm:ss</c>, and durations as <c>[d.]hh:mm:ss</c>.
    /// </summary>
    /// <param name="value">The field value.</param>
    /// <returns>The formatted value, or <see langword="null"/> if the value is missing.</returns>
    internal static string? Format(object? value) => value switch
    {
        null => null,
        bool flag => flag ? Yes : No,
        DateTime dateTime => dateTime.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
        TimeSpan timeSpan => TruncateToSeconds(timeSpan).ToString("c", CultureInfo.InvariantCulture),
        double number => double.IsNaN(number) || double.IsInfinity(number)
            ? null
            : number.ToString("R", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    internal static TimeSpan TruncateToSeconds(TimeSpan timeSpan) =>
        TimeSpan.FromTicks(timeSpan.Ticks - timeSpan.Ticks % TimeSpan.TicksPerSecond);
}
