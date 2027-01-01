// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateTimeToken.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

using Hourglass.Extensions;
using Hourglass.Properties;

namespace Hourglass.Parsing;

/// <summary>
/// Represents an instant in time.
/// </summary>
public sealed partial class DateTimeToken : TimerStartToken
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeToken"/> class.
    /// </summary>
    public DateTimeToken()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeToken"/> class.
    /// </summary>
    /// <param name="dateToken">The date part of an instant in time.</param>
    /// <param name="timeToken">The time part of an instant in time.</param>
    public DateTimeToken(DateToken dateToken, TimeToken timeToken)
    {
        DateToken = dateToken;
        TimeToken = timeToken;
    }

    /// <summary>
    /// Gets or sets the date part of the date and time represented by this token.
    /// </summary>
    public DateToken? DateToken { get; init; }

    /// <summary>
    /// Gets or sets the time part of the date and time represented by this token.
    /// </summary>
    public TimeToken? TimeToken { get; init; }

    /// <summary>
    /// Gets or sets the UTC date and time represented by this token if it was specified with a time zone, or <see
    /// langword="null"/> otherwise. When set, it is used instead of the <see cref="DateToken"/> and <see
    /// cref="TimeToken"/>, which hold the local date and time when the token was parsed, so that the token follows
    /// the system time zone changes.
    /// </summary>
    public DateTime? UtcDateTime { get; init; }

    /// <summary>
    /// Returns a value indicating whether the <see cref="UtcDateTime"/> should be serialized.
    /// </summary>
    /// <returns><see langword="true"/> if the <see cref="UtcDateTime"/> is set, or <see langword="false"/>
    /// otherwise.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool ShouldSerializeUtcDateTime() => UtcDateTime is not null;

    /// <inheritdoc />
    protected override bool IsValid => DateToken?.IsValid == true && TimeToken?.IsValid == true;

    /// <summary>
    /// Returns a <see cref="DateTimeToken"/> for the specified local date and time.
    /// </summary>
    /// <param name="localDateTime">The local date and time.</param>
    /// <param name="utcDateTime">The UTC date and time if the date and time was specified with a time zone, or <see
    /// langword="null"/> otherwise.</param>
    /// <returns>A <see cref="DateTimeToken"/> for the specified local date and time.</returns>
    private static DateTimeToken FromLocalDateTime(DateTime localDateTime, DateTime? utcDateTime = null)
    {
        NormalTimeToken timeToken = new()
        {
            Minute = localDateTime.Minute,
            Second = localDateTime.Second
        };
        timeToken.SetHourFrom24HourClock(localDateTime.Hour);

        return new(
            new NormalDateToken { Year = localDateTime.Year, Month = localDateTime.Month, Day = localDateTime.Day },
            timeToken)
        {
            UtcDateTime = utcDateTime
        };
    }

    /// <summary>
    /// Returns a <see cref="DateTimeToken"/> for the <see cref="UtcDateTime"/> in the current local time zone.
    /// </summary>
    /// <param name="utcDateTime">The UTC date and time.</param>
    /// <returns>A <see cref="DateTimeToken"/> for the <see cref="UtcDateTime"/> in the current local time
    /// zone.</returns>
    /// <exception cref="InvalidOperationException">If the local date and time is out of range.</exception>
    private static DateTimeToken FromUtcDateTime(DateTime utcDateTime)
    {
        if (!TryGetLocalDateTime(utcDateTime, out DateTime localDateTime))
        {
            throw new InvalidOperationException("The local date and time is out of range.");
        }

        return FromLocalDateTime(localDateTime);
    }

    /// <summary>
    /// Converts a UTC date and time to the current local time zone without clamping it as <see
    /// cref="DateTime.ToLocalTime"/> does.
    /// </summary>
    /// <param name="utcDateTime">The UTC date and time. <see cref="DateTimeKind.Unspecified"/> is treated as
    /// UTC.</param>
    /// <param name="localDateTime">The local date and time.</param>
    /// <returns><see langword="true"/> if the local date and time is in range, or <see langword="false"/>
    /// otherwise.</returns>
    private static bool TryGetLocalDateTime(DateTime utcDateTime, out DateTime localDateTime)
    {
        if (utcDateTime.Kind == DateTimeKind.Local)
        {
            localDateTime = utcDateTime;
            return true;
        }

        utcDateTime = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(utcDateTime);

        long ticks = utcDateTime.Ticks + offset.Ticks;
        if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
        {
            localDateTime = default;
            return false;
        }

        localDateTime = new(ticks, DateTimeKind.Local);
        return true;
    }

    /// <inheritdoc />
    public override DateTime GetEndTime(DateTime startTime)
    {
        DateTime dateTime = GetUncheckedEndTime(startTime);

        if (dateTime < startTime)
        {
            throw new InvalidOperationException("dateTime < startTime");
        }

        return dateTime;
    }

    /// <inheritdoc />
    internal override DateTime GetUncheckedEndTime(DateTime startTime)
    {
        if (UtcDateTime is { } utcDateTime)
        {
            return FromUtcDateTime(utcDateTime).GetUncheckedEndTime(startTime);
        }

        ThrowIfNotValid();

        DateTime datePart = DateToken!.ToDateTime(startTime, true /* inclusive */);
        DateTime dateTime = TimeToken!.ToDateTime(startTime, datePart);

        if (dateTime <= startTime)
        {
            datePart = DateToken.ToDateTime(startTime, false /* inclusive */);
            dateTime = TimeToken.ToDateTime(startTime, datePart);
        }

        return dateTime;
    }

    /// <inheritdoc />
    protected override string ToString(IFormatProvider provider)
    {
        try
        {
            if (UtcDateTime is { } utcDateTime)
            {
                return FromUtcDateTime(utcDateTime).ToString(provider);
            }

            ThrowIfNotValid();

            string datePart = DateToken!.ToString(provider);
            string timePart = TimeToken!.ToString(provider);

            // Date and time
            if (!string.IsNullOrWhiteSpace(datePart) && !string.IsNullOrWhiteSpace(timePart))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenDateTimeFormatString), provider),
                    datePart,
                    timePart);
            }

            // Date only
            if (!string.IsNullOrWhiteSpace(datePart))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenDateOnlyFormatString), provider),
                    datePart);
            }

            // Time only
            if (!string.IsNullOrWhiteSpace(timePart))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenTimeOnlyFormatString), provider),
                    timePart);
            }

            // Empty
            return string.Empty;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return GetType().ToString();
        }
    }

    /// <summary>
    /// Parses <see cref="DateTimeToken"/> strings.
    /// </summary>
    public new sealed partial class Parser : TimerStartToken.Parser
    {
        /// <summary>
        /// Singleton instance of the <see cref="Parser"/> class.
        /// </summary>
        public static readonly Parser Instance = new();

        /// <summary>
        /// Format used to parse a normalized ISO 8601 date and time without a time zone.
        /// </summary>
        private const string Iso8601Format = "yyyy-MM-dd'T'HH:mm:ss";

        /// <summary>
        /// The maximum absolute ISO 8601 time zone offset.
        /// </summary>
        private static readonly TimeSpan MaxIso8601Offset = TimeSpan.FromHours(14);

        /// <summary>
        /// Matches an ISO 8601 date and time (e.g., <c>2026-12-02T14:39:47.123+02:00</c>). Fractional seconds are
        /// ignored; a time zone (<c>Z</c> or an offset) is converted to local time.
        /// </summary>
        [GeneratedRegex(
            """
            ^(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})
            T(?<hour>[0-9]{2}):(?<minute>[0-9]{2})
            (:(?<second>[0-9]{2})([.,][0-9]+)?)?
            ((?<utc>Z)|(?<offsetHours>[+-][0-9]{2})(:?(?<offsetMinutes>[0-9]{2}))?)?$
            """,
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
        private static partial Regex Iso8601Regex();

        /// <summary>
        /// Prevents a default instance of the <see cref="Parser"/> class from being created.
        /// </summary>
        private Parser()
        {
        }

        /// <inheritdoc />
        protected override TimerStartToken ParseInternal(string str, IFormatProvider provider)
        {
            if (TryParseIso8601(str, out DateTimeToken? iso8601Token))
            {
                return iso8601Token!;
            }

            foreach (PatternDefinition patternDefinition in GetAllDateTimePatternDefinitions(provider))
            {
                try
                {
                    Match match = Regex.Match(str, patternDefinition.Pattern, RegexOptions);
                    if (match.Success)
                    {
                        DateTimeToken dateTimeToken = new(
                            patternDefinition.DateTokenParser.Parse(match, provider),
                            patternDefinition.TimeTokenParser.Parse(match, provider));

                        if (dateTimeToken.IsValid)
                        {
                            return dateTimeToken;
                        }
                    }
                }
                catch (Exception ex) when (ex.CanBeHandled())
                {
                    // Try the next pattern set
                }
            }

            // Could not find a matching pattern
            throw new FormatException();
        }

        /// <summary>
        /// Parses an ISO 8601 date and time string (e.g., <c>2026-12-02T14:39:47</c>) into a <see
        /// cref="DateTimeToken"/> in local time.
        /// </summary>
        /// <param name="str">A string.</param>
        /// <param name="dateTimeToken">The <see cref="DateTimeToken"/> parsed from the string, or <see
        /// langword="null"/> if the string is not a valid ISO 8601 date and time.</param>
        /// <returns><see langword="true"/> if the string was parsed successfully, or <see langword="false"/>
        /// otherwise.</returns>
        private static bool TryParseIso8601(string str, out DateTimeToken? dateTimeToken)
        {
            dateTimeToken = null;

            Match match = Iso8601Regex().Match(str);
            if (!match.Success)
            {
                return false;
            }

            string date = match.Groups["date"].Value;
            string hour = match.Groups["hour"].Value;
            string minute = match.Groups["minute"].Value;
            string second = match.Groups["second"].Success ? match.Groups["second"].Value : "00";
            string normalized = $"""{date}T{hour}:{minute}:{second}""";

            if (!DateTime.TryParseExact(normalized, Iso8601Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime))
            {
                return false;
            }

            if (!TryGetIso8601Offset(match, out TimeSpan? offset))
            {
                return false;
            }

            if (offset is null)
            {
                dateTimeToken = FromLocalDateTime(dateTime);
                return true;
            }

            DateTime utcDateTime;
            try
            {
                utcDateTime = DateTime.SpecifyKind(dateTime - offset.Value, DateTimeKind.Utc);
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }

            if (!TryGetLocalDateTime(utcDateTime, out DateTime localDateTime))
            {
                return false;
            }

            dateTimeToken = FromLocalDateTime(localDateTime, utcDateTime);
            return true;
        }

        /// <summary>
        /// Returns a value indicating whether the specified string is an ISO 8601 date and time with a valid time
        /// zone (<c>Z</c> or an offset), which must not be treated as a timer offset.
        /// </summary>
        /// <param name="str">A string.</param>
        /// <returns><see langword="true"/> if the specified string is an ISO 8601 date and time with a valid time
        /// zone, or <see langword="false"/> otherwise.</returns>
        internal static bool IsIso8601WithValidTimeZone(string str)
        {
            Match match = Iso8601Regex().Match(str.Trim());
            return match.Success && TryGetIso8601Offset(match, out TimeSpan? offset) && offset is not null;
        }

        /// <summary>
        /// Gets the time zone offset of an ISO 8601 date and time.
        /// </summary>
        /// <param name="match">A successful <see cref="Iso8601Regex"/> match.</param>
        /// <param name="offset">The time zone offset, or <see langword="null"/> if there is no time zone.</param>
        /// <returns><see langword="true"/> if there is no time zone or the time zone is valid, or <see
        /// langword="false"/> otherwise.</returns>
        private static bool TryGetIso8601Offset(Match match, out TimeSpan? offset)
        {
            offset = null;

            if (match.Groups["utc"].Success)
            {
                offset = TimeSpan.Zero;
                return true;
            }

            Group offsetHoursGroup = match.Groups["offsetHours"];
            if (!offsetHoursGroup.Success)
            {
                return true;
            }

            int hours = int.Parse(offsetHoursGroup.Value.Substring(1), CultureInfo.InvariantCulture);
            int minutes = match.Groups["offsetMinutes"].Success
                ? int.Parse(match.Groups["offsetMinutes"].Value, CultureInfo.InvariantCulture)
                : 0;

            TimeSpan value = new(hours, minutes, 0);
            if (minutes > 59 || value > MaxIso8601Offset)
            {
                return false;
            }

            offset = offsetHoursGroup.Value[0] == '-' ? value.Negate() : value;
            return true;
        }

        /// <summary>
        /// Returns a list of <see cref="PatternDefinition"/> objects representing the patterns supported by the
        /// combination of each of the <see cref="DateToken.Parser"/>s and <see cref="TimeToken.Parser"/>s, but
        /// favoring <see cref="PatternDefinition"/> objects where one of the parsers is the <see
        /// cref="EmptyTimeToken.Parser"/> or the <see cref="EmptyDateToken.Parser"/>.
        /// </summary>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A list of <see cref="PatternDefinition"/> objects.</returns>
        private static List<PatternDefinition> GetAllDateTimePatternDefinitions(IFormatProvider provider)
        {
            return
            [
                ..GetDatePatternDefinitions(provider),
                ..GetTimePatternDefinitions(provider),
                ..GetDateTimePatternDefinitions(provider)
            ];
        }

        /// <summary>
        /// Returns a list of <see cref="PatternDefinition"/> objects representing the patterns supported by each
        /// of the <see cref="DateToken.Parser"/>s alone.
        /// </summary>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A list of <see cref="PatternDefinition"/> objects.</returns>
        private static List<PatternDefinition> GetDatePatternDefinitions(IFormatProvider provider)
        {
            List<PatternDefinition> list = [];

            foreach (DateToken.Parser dateTokenParser in DateToken.Parsers)
            {
                list.AddRange(GetDateTimePatternDefinitions(dateTokenParser, EmptyTimeToken.Parser.Instance, provider));
            }

            return list;
        }

        /// <summary>
        /// Returns a list of <see cref="PatternDefinition"/> objects representing the patterns supported by each
        /// of the <see cref="TimeToken.Parser"/>s alone.
        /// </summary>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A list of <see cref="PatternDefinition"/> objects.</returns>
        private static List<PatternDefinition> GetTimePatternDefinitions(IFormatProvider provider)
        {
            List<PatternDefinition> list = [];

            foreach (TimeToken.Parser timeTokenParser in TimeToken.Parsers)
            {
                list.AddRange(GetDateTimePatternDefinitions(EmptyDateToken.Parser.Instance, timeTokenParser, provider));
            }

            return list;
        }

        /// <summary>
        /// Returns a list of <see cref="PatternDefinition"/> objects representing the patterns supported by the
        /// combination of each of the <see cref="DateToken.Parser"/>s and <see cref="TimeToken.Parser"/>s.
        /// </summary>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A list of <see cref="PatternDefinition"/> objects.</returns>
        private static List<PatternDefinition> GetDateTimePatternDefinitions(IFormatProvider provider)
        {
            List<PatternDefinition> list = [];

            foreach (DateToken.Parser dateTokenParser in DateToken.Parsers)
            {
                foreach (TimeToken.Parser timeTokenParser in TimeToken.Parsers)
                {
                    list.AddRange(GetDateTimePatternDefinitions(dateTokenParser, timeTokenParser, provider));
                }
            }

            return list;
        }

        /// <summary>
        /// Returns a list of <see cref="PatternDefinition"/> objects representing the patterns supported by the
        /// combination of the specified <see cref="DateToken.Parser"/> and <see cref="TimeToken.Parser"/>.
        /// </summary>
        /// <param name="dateTokenParser">A <see cref="DateToken.Parser"/>.</param>
        /// <param name="timeTokenParser">A <see cref="TimeToken.Parser"/>.</param>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A list of <see cref="PatternDefinition"/> objects.</returns>
        private static List<PatternDefinition> GetDateTimePatternDefinitions(DateToken.Parser dateTokenParser, TimeToken.Parser timeTokenParser, IFormatProvider provider)
        {
            if (!dateTokenParser.IsCompatibleWith(timeTokenParser) || !timeTokenParser.IsCompatibleWith(dateTokenParser))
            {
                return [];
            }

            List<PatternDefinition> list = [];

            foreach (string datePartPattern in dateTokenParser.GetPatterns(provider))
            {
                foreach (string timePartPattern in timeTokenParser.GetPatterns(provider))
                {
                    string dateTimePattern = GetDateTimePattern(datePartPattern, timePartPattern, provider);
                    list.Add(new(dateTokenParser, timeTokenParser, dateTimePattern));

                    string timeDatePattern = GetTimeDatePattern(timePartPattern, datePartPattern, provider);
                    list.Add(new(dateTokenParser, timeTokenParser, timeDatePattern));
                }
            }

            return list;
        }

        /// <summary>
        /// Returns a regular expression that is the concatenation of a date token pattern and a time token
        /// pattern, with an appropriate separator.
        /// </summary>
        /// <param name="datePartPattern">A date part regular expression.</param>
        /// <param name="timePartPattern">A time part regular expression.</param>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A regular expression that is the concatenation of a date token pattern and a time token
        /// pattern.</returns>
        private static string GetDateTimePattern(string datePartPattern, string timePartPattern, IFormatProvider provider)
        {
            if (string.IsNullOrWhiteSpace(datePartPattern) && string.IsNullOrWhiteSpace(timePartPattern))
            {
                throw new ArgumentException(@"Empty pattern", nameof(datePartPattern));
            }

            // Date pattern only
            if (string.IsNullOrWhiteSpace(timePartPattern))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenDateOnlyPatternFormatString), provider),
                    datePartPattern);
            }

            // Time pattern only
            if (string.IsNullOrWhiteSpace(datePartPattern))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenTimeOnlyPatternFormatString), provider),
                    timePartPattern);
            }

            // Date and time pattern
            return string.Format(
                Resources.ResourceManager.GetEffectiveProvider(provider),
                Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenDateTimePatternFormatString), provider),
                datePartPattern,
                timePartPattern);
        }

        /// <summary>
        /// Returns a regular expression that is the concatenation of a time token pattern and a date token
        /// pattern, with an appropriate separator.
        /// </summary>
        /// <param name="timePartPattern">A time part regular expression.</param>
        /// <param name="datePartPattern">A date part regular expression.</param>
        /// <param name="provider">The <see cref="IFormatProvider"/> that will be used when parsing.</param>
        /// <returns>A regular expression that is the concatenation of a time token pattern and a date token
        /// pattern.</returns>
        private static string GetTimeDatePattern(string timePartPattern, string datePartPattern, IFormatProvider provider)
        {
            if (string.IsNullOrWhiteSpace(timePartPattern) && string.IsNullOrWhiteSpace(datePartPattern))
            {
                throw new ArgumentException(@"Empty pattern", nameof(timePartPattern));
            }

            // Time pattern only
            if (string.IsNullOrWhiteSpace(datePartPattern))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenTimeOnlyPatternFormatString), provider),
                    timePartPattern);
            }

            // Date pattern only
            if (string.IsNullOrWhiteSpace(timePartPattern))
            {
                return string.Format(
                    Resources.ResourceManager.GetEffectiveProvider(provider),
                    Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenDateOnlyPatternFormatString), provider),
                    datePartPattern);
            }

            // Time and date pattern
            return string.Format(
                Resources.ResourceManager.GetEffectiveProvider(provider),
                Resources.ResourceManager.GetString(nameof(Resources.DateTimeTokenTimeDatePatternFormatString), provider),
                timePartPattern,
                datePartPattern);
        }

        /// <summary>
        /// Defines a pattern that matches a <see cref="DateTimeToken"/>.
        /// </summary>
        private sealed class PatternDefinition
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="PatternDefinition"/> class.
            /// </summary>
            /// <param name="dateTokenParser">The <see cref="DateToken.Parser"/> for the date token part of the
            /// pattern.</param>
            /// <param name="timeTokenParser">The <see cref="TimeToken.Parser"/> for the time token part of the
            /// pattern.</param>
            /// <param name="pattern">The regular expression that matches a <see cref="DateTimeToken"/>.</param>
            public PatternDefinition(DateToken.Parser dateTokenParser, TimeToken.Parser timeTokenParser, string pattern)
            {
                DateTokenParser = dateTokenParser;
                TimeTokenParser = timeTokenParser;
                Pattern = pattern;
            }

            /// <summary>
            /// Gets the <see cref="DateToken.Parser"/> for the date token part of the pattern.
            /// </summary>
            public DateToken.Parser DateTokenParser { get; }

            /// <summary>
            /// Gets the <see cref="TimeToken.Parser"/> for the time token part of the pattern.
            /// </summary>
            public TimeToken.Parser TimeTokenParser { get; }

            /// <summary>
            /// Gets the regular expression that matches a <see cref="DateTimeToken"/>.
            /// </summary>
            public string Pattern { get; }
        }
    }
}