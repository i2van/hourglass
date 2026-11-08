using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;

using Hourglass.Extensions;
using Hourglass.Properties;
using Hourglass.Timing;

namespace Hourglass.Serialization;

/// <summary>
/// Builds the command-line arguments for the app run on the timer events.
/// </summary>
/// <remarks>
/// The arguments may contain the <c>{Name}</c> or <c>{Name:format}</c> placeholders, where the <c>Name</c> is the
/// case-insensitive <c>Event</c>, <c>EventTime</c>, <c>Json</c> or timers report field name, and the <c>format</c> is
/// the .NET format string applied with the invariant culture. <c>{{</c> and <c>}}</c> are the literal braces. Each
/// argument containing placeholders is quoted as a whole if needed, so the values are passed as is.
/// </remarks>
public static class TimerEventAppArguments
{
    /// <summary>
    /// The name of the placeholder replaced with the timer data in the JSON format.
    /// </summary>
    public const string JsonPlaceholderName = "Json";

    private const string ValidationEventName = nameof(TimerBase.Started);

    // Whitespace and double quotes split or end the argument, and the rest are special to the command processor.
    private static readonly char[] CharsRequiringQuotes =
        [' ', '\t', '\r', '\n', '\v', '"', '&', '|', '<', '>', '^', '%', '!', '(', ')', ',', ';', '='];

    // The command processor runs, redirects or groups the commands at these characters if they are not within double
    // quotes.
    private static readonly char[] CommandProcessorSpecialChars = ['&', '|', '<', '>', '^', '(', ')'];

    // Every value that can be formatted is present, so each placeholder format is validated against its value type.
    private static readonly TimerReport.Entry ValidationEntry = new(new TimerInfo
    {
        State = TimerState.Running,
        StartTime = DateTime.Now,
        EndTime = DateTime.Now,
        TimeElapsed = TimeSpan.Zero,
        TimeLeft = TimeSpan.Zero,
        TotalTime = TimeSpan.Zero,
        TimeExpired = TimeSpan.Zero,
        Options = new TimerOptionsInfo
        {
            WindowSize = new WindowSizeInfo { RestoreBounds = new Rect(0, 0, 1, 1) }
        }
    }, string.Empty);

    private abstract record Segment;

    private sealed record Literal(string Text) : Segment;

    private sealed record Placeholder(string Text, string Name, string? Format) : Segment;

    /// <summary>
    /// Validates the arguments.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The error message if the arguments contain an unmatched brace, an unknown placeholder or an invalid
    /// placeholder format, or <see langword="null"/> otherwise.</returns>
    public static string? Validate(string? arguments)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return null;
        }

        return TryParse(arguments!, out List<Segment> segments)
            ? GetPlaceholderError(segments)
            : Resources.TimerEventAppWindowUnmatchedBraceText;
    }

    /// <summary>
    /// Validates the placeholders against the <see cref="ValidationEntry"/>, so each placeholder format is validated
    /// even if the placeholder value is missing at the timer event.
    /// </summary>
    /// <param name="segments">The parsed arguments.</param>
    /// <returns>The error message if the arguments contain an unknown placeholder or an invalid placeholder format, or
    /// <see langword="null"/> otherwise.</returns>
    private static string? GetPlaceholderError(List<Segment> segments)
    {
        foreach (Placeholder placeholder in segments.OfType<Placeholder>())
        {
            if (!TryGetValue(placeholder.Name, ValidationEventName, DateTime.Now, ValidationEntry, out object? value))
            {
                return string.Format(CultureInfo.CurrentCulture, Resources.TimerEventAppWindowUnknownPlaceholderFormatString, placeholder.Text);
            }

            if (!TryFormat(value, placeholder.Format, out _))
            {
                return string.Format(CultureInfo.CurrentCulture, Resources.TimerEventAppWindowInvalidPlaceholderFormatFormatString, placeholder.Text);
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the command-line arguments for the app: the timer data in the JSON format as the only argument if the
    /// <paramref name="arguments"/> are empty, or the <paramref name="arguments"/> with the placeholders replaced
    /// otherwise.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="eventName">The timer event name, e.g., <c>Expired</c>.</param>
    /// <param name="eventTime">The local time of the timer event.</param>
    /// <param name="entry">The timer.</param>
    /// <param name="batchFile">A value indicating whether the app is a batch file, so the values are quoted for the
    /// command processor.</param>
    /// <returns>The command-line arguments, or <see langword="null"/> if the <paramref name="arguments"/> are invalid.
    /// </returns>
    public static string? Build(string? arguments, string eventName, DateTime eventTime, TimerReport.Entry entry, bool batchFile)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return ProcessExtensions.QuoteArgument(TimerReport.ToJson(eventName, eventTime, entry));
        }

        if (!TryParse(arguments!, out List<Segment> segments) || GetPlaceholderError(segments) is not null)
        {
            return null;
        }

        // The literal characters and the placeholder values.
        List<object> items = [];

        foreach (Segment segment in segments)
        {
            switch (segment)
            {
                case Literal literal:
                    items.AddRange(literal.Text.Cast<object>());
                    break;

                case Placeholder placeholder:
                    if (!TryGetValue(placeholder.Name, eventName, eventTime, entry, out object? value) ||
                        !TryFormat(value, placeholder.Format, out string text))
                    {
                        return null;
                    }

                    items.Add(text);
                    break;
            }
        }

        StringBuilder commandLine = new();

        // The arguments are split as the CommandLineToArgvW does. The argument containing placeholders is unquoted,
        // the values are inserted as is, and the whole argument is quoted again, while other arguments are kept as is,
        // unless a value with an odd number of double quotes has inverted the command processor quoting.
        StringBuilder rawArgument = new();
        StringBuilder argument = new();
        bool hasPlaceholder = false;
        bool quoted = false;
        bool commandProcessorQuoted = false;
        int backslashes = 0;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is string value)
            {
                argument.Append('\\', backslashes).Append(value);
                backslashes = 0;
                hasPlaceholder = true;
                continue;
            }

            char c = (char)items[i];

            switch (c)
            {
                case ' ' or '\t' when !quoted:
                    argument.Append('\\', backslashes);
                    backslashes = 0;
                    AppendArgument();
                    commandLine.Append(c);
                    continue;

                case '\\':
                    backslashes++;
                    break;

                case '"':
                    // 2n backslashes followed by a double quote are n backslashes and the quoting toggle, and 2n+1
                    // backslashes followed by a double quote are n backslashes and a double quote.
                    argument.Append('\\', backslashes / 2);

                    if (backslashes % 2 == 1)
                    {
                        argument.Append(c);
                    }
                    else if (quoted && i + 1 < items.Count && items[i + 1] is '"')
                    {
                        // The doubled double quote within double quotes is a double quote ending the quoting.
                        argument.Append(c);
                        rawArgument.Append(c);
                        quoted = false;
                        i++;
                    }
                    else
                    {
                        quoted = !quoted;
                    }

                    backslashes = 0;
                    break;

                default:
                    argument.Append('\\', backslashes).Append(c);
                    backslashes = 0;
                    break;
            }

            rawArgument.Append(c);
        }

        argument.Append('\\', backslashes);
        AppendArgument();

        return commandLine.ToString();

        void AppendArgument()
        {
            if (hasPlaceholder)
            {
                commandLine.Append(batchFile
                    ? QuoteArgumentForCommandProcessor(argument.ToString(), ref commandProcessorQuoted)
                    : QuoteArgumentIfNeeded(argument.ToString()));
            }
            else if (batchFile && commandProcessorQuoted && rawArgument.Length > 0)
            {
                // The user quotes would be inverted for the command processor, so the argument is quoted again.
                commandLine.Append(QuoteArgumentForCommandProcessor(argument.ToString(), ref commandProcessorQuoted));
            }
            else
            {
                string text = rawArgument.ToString();

                commandLine.Append(text);

                // The command processor toggles the quoting at each double quote.
                if (text.Count(static ch => ch == '"') % 2 == 1)
                {
                    commandProcessorQuoted = !commandProcessorQuoted;
                }
            }

            rawArgument.Clear();
            argument.Clear();
            hasPlaceholder = false;
        }
    }

    private static bool TryParse(string arguments, out List<Segment> segments)
    {
        segments = [];
        StringBuilder literal = new();

        for (int i = 0; i < arguments.Length; i++)
        {
            char c = arguments[i];
            bool doubled = i + 1 < arguments.Length && arguments[i + 1] == c;

            switch (c)
            {
                case '{' or '}' when doubled:
                    literal.Append(c);
                    i++;
                    break;

                case '}':
                    return false;

                case '{':
                    int end = arguments.IndexOf('}', i + 1);

                    if (end < 0 || arguments.IndexOf('{', i + 1, end - i - 1) >= 0)
                    {
                        return false;
                    }

                    if (literal.Length > 0)
                    {
                        segments.Add(new Literal(literal.ToString()));
                        literal.Clear();
                    }

                    string content = arguments.Substring(i + 1, end - i - 1);
                    int colon = content.IndexOf(':');

                    segments.Add(colon < 0
                        ? new Placeholder(arguments.Substring(i, end - i + 1), content, null)
                        : new Placeholder(arguments.Substring(i, end - i + 1), content.Substring(0, colon), content.Substring(colon + 1)));

                    i = end;
                    break;

                default:
                    literal.Append(c);
                    break;
            }
        }

        if (literal.Length > 0)
        {
            segments.Add(new Literal(literal.ToString()));
        }

        return true;
    }

    private static bool TryGetValue(string name, string eventName, DateTime eventTime, TimerReport.Entry entry, out object? value)
    {
        if (string.Equals(name, TimerReport.EventPropertyName, StringComparison.OrdinalIgnoreCase))
        {
            value = eventName;
            return true;
        }

        if (string.Equals(name, TimerReport.EventTimePropertyName, StringComparison.OrdinalIgnoreCase))
        {
            value = eventTime;
            return true;
        }

        if (string.Equals(name, JsonPlaceholderName, StringComparison.OrdinalIgnoreCase))
        {
            value = TimerReport.ToJson(eventName, eventTime, entry);
            return true;
        }

        return TimerReport.TryGetFieldValue(name, entry, out value);
    }

    private static bool TryFormat(object? value, string? format, out string text)
    {
        try
        {
            text = value switch
            {
                null => string.Empty,
                bool flag => flag ? "true" : "false",
                _ when string.IsNullOrEmpty(format) => TimerReport.Format(value) ?? string.Empty,
                TimeSpan timeSpan => TimerReport.TruncateToSeconds(timeSpan).ToString(format, CultureInfo.InvariantCulture),
                IFormattable formattable => formattable.ToString(format, CultureInfo.InvariantCulture),
                _ => TimerReport.Format(value) ?? string.Empty
            };

            return true;
        }
        catch (FormatException)
        {
            text = string.Empty;
            return false;
        }
    }

    /// <summary>
    /// Returns the argument quoted if it is empty or contains a character requiring quotes, so it is passed as is.
    /// </summary>
    /// <param name="argument">The argument.</param>
    /// <returns>The argument quoted if needed.</returns>
    private static string QuoteArgumentIfNeeded(string argument) =>
        argument.Length > 0 && argument.IndexOfAny(CharsRequiringQuotes) < 0
            ? argument
            : ProcessExtensions.QuoteArgument(argument);

    /// <summary>
    /// Returns the argument quoted if needed, so it is passed as is, and the command processor sees its special
    /// characters within double quotes.
    /// </summary>
    /// <remarks>
    /// The command processor ignores backslashes and toggles the quoting at each double quote, so each escaped double
    /// quote inverts its quoting relative to the argument quoting. The double quotes enclosing the argument parts are
    /// placed so that the whitespace is within the argument quoting, and the special characters are within the command
    /// processor quoting. The double quotes are never doubled, as the apps read the doubled double quotes differently.
    /// </remarks>
    /// <param name="argument">The argument.</param>
    /// <param name="commandProcessorQuoted">A value indicating whether the command processor quoting is on before and
    /// after the argument.</param>
    /// <returns>The argument quoted if needed.</returns>
    private static string QuoteArgumentForCommandProcessor(string argument, ref bool commandProcessorQuoted)
    {
        if (argument.Length > 0 && argument.IndexOfAny(CharsRequiringQuotes) < 0)
        {
            return argument;
        }

        StringBuilder quoted = new();
        bool argumentQuoted = false;
        bool commandQuoted = commandProcessorQuoted;
        int backslashes = 0;

        ToggleQuoting();

        foreach (char c in argument)
        {
            switch (c)
            {
                case '\\':
                    backslashes++;
                    continue;

                case '"':
                    quoted.Append('\\', backslashes * 2 + 1).Append(c);
                    backslashes = 0;
                    commandQuoted = !commandQuoted;
                    continue;

                case ' ' or '\t' when !argumentQuoted:
                    ToggleQuoting();
                    break;

                default:
                    if (!commandQuoted && Array.IndexOf(CommandProcessorSpecialChars, c) >= 0)
                    {
                        ToggleQuoting();
                    }

                    break;
            }

            quoted.Append('\\', backslashes).Append(c);
            backslashes = 0;
        }

        if (argumentQuoted)
        {
            ToggleQuoting();
        }
        else
        {
            quoted.Append('\\', backslashes);
        }

        commandProcessorQuoted = commandQuoted;

        return quoted.ToString();

        void ToggleQuoting()
        {
            // The backslashes preceding the double quote are doubled to stay literal.
            quoted.Append('\\', backslashes * 2).Append('"');
            backslashes = 0;
            argumentQuoted = !argumentQuoted;
            commandQuoted = !commandQuoted;
        }
    }
}
