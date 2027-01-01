using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Hourglass.Serialization;
using Hourglass.Timing;

using TUnit.Assertions.Enums;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="TimerReport"/> class.
/// </summary>
public sealed class TimerReportTest
{
    #region EscapeField

    /// <summary>
    /// Tests that <see cref="TimerReport.EscapeField"/> returns the field as is when the field does not contain a
    /// comma, double quote, CR or LF.
    /// </summary>
    [Test]
    public async Task EscapeFieldWithoutSpecialCharactersReturnsFieldAsIs()
    {
        // Act
        string actual = TimerReport.EscapeField("My title 5 minutes");

        // Assert
        await Assert.That(actual).IsEqualTo("My title 5 minutes");
    }

    /// <summary>
    /// Tests that <see cref="TimerReport.EscapeField"/> returns an empty string for a <see langword="null"/> field.
    /// </summary>
    [Test]
    public async Task EscapeFieldWithNullReturnsEmptyString()
    {
        // Act
        string actual = TimerReport.EscapeField(null);

        // Assert
        await Assert.That(actual).IsEqualTo(string.Empty);
    }

    /// <summary>
    /// Tests that <see cref="TimerReport.EscapeField"/> encloses the field in double quotes and doubles each double
    /// quote when the field contains a comma, double quote, CR or LF.
    /// </summary>
    [Test]
    public async Task EscapeFieldWithSpecialCharactersReturnsQuotedField()
    {
        // Act & Assert
        await Assert.That(TimerReport.EscapeField("a,b")).IsEqualTo("\"a,b\"");
        await Assert.That(TimerReport.EscapeField("a \"b\" c")).IsEqualTo("\"a \"\"b\"\" c\"");
        await Assert.That(TimerReport.EscapeField("a\rb")).IsEqualTo("\"a\rb\"");
        await Assert.That(TimerReport.EscapeField("a\nb")).IsEqualTo("\"a\nb\"");
    }

    #endregion

    #region GetDefaultFileName

    /// <summary>
    /// Tests that <see cref="TimerReport.GetDefaultFileName"/> returns the app name followed by the local time in the
    /// ISO 8601 basic format without time zone.
    /// </summary>
    [Test]
    public async Task GetDefaultFileNameReturnsAppNameWithLocalTime()
    {
        // Arrange
        DateTime time = new(2024, 3, 13, 10, 5, 9, DateTimeKind.Local);

        // Act
        string actual = TimerReport.GetDefaultFileName(time);

        // Assert
        await Assert.That(actual).IsEqualTo("Hourglass-20240313T100509");
    }

    #endregion

    #region ToCsv

    /// <summary>
    /// Tests that <see cref="TimerReport.ToCsv"/> returns the header record followed by the record for each timer,
    /// where each record ends with CRLF, has the same number of fields and the field values round-trip.
    /// </summary>
    [Test]
    public async Task ToCsvReturnsHeaderAndRecordForEachTimer()
    {
        // Arrange
        const string title = "Tea, \"green\"\r\nhot";
        TimerReport.Entry[] entries =
        [
            new(new TimerInfo
            {
                State = TimerState.Running,
                StartTime = new DateTime(2024, 3, 13, 10, 0, 0),
                TotalTime = TimeSpan.FromMinutes(5),
                Iteration = 2,
                Options = new TimerOptionsInfo { Title = title, AlwaysOnTop = true, Opacity = 80 }
            }, "5 minutes left", "Dark Red", true),
            new(new TimerInfo(), "Stopped")
        ];

        // Act
        string actual = TimerReport.ToCsv(entries);

        // Assert
        List<string[]> records = await ParseCsv(actual);
        string[] header = records[0];

        await Assert.That(records.Count).IsEqualTo(3);
        await Assert.That(records.All(record => record.Length == header.Length)).IsTrue();
        await Assert.That(header.Distinct().Count()).IsEqualTo(header.Length);
        await Assert.That(header[0]).IsEqualTo("Title");
        await Assert.That(header[1]).IsEqualTo("Status");

        await Assert.That(Field(1, "Title")).IsEqualTo(title);
        await Assert.That(Field(1, "Status")).IsEqualTo("5 minutes left");
        await Assert.That(Field(1, "State")).IsEqualTo("Running");
        await Assert.That(Field(1, "StartTime")).IsEqualTo("2024-03-13T10:00:00");
        await Assert.That(Field(1, "EndTime")).IsEqualTo(string.Empty);
        await Assert.That(Field(1, "TotalTime")).IsEqualTo("00:05:00");
        await Assert.That(Field(1, "Iteration")).IsEqualTo("2");
        await Assert.That(Field(1, "AlwaysOnTop")).IsEqualTo("Yes");
        await Assert.That(Field(1, "LoopTimer")).IsEqualTo("No");
        await Assert.That(Field(1, "Opacity")).IsEqualTo("80");
        await Assert.That(Field(1, "ThemeName")).IsEqualTo("Dark Red");
        await Assert.That(Field(1, "IsDarkTheme")).IsEqualTo("Yes");
        await Assert.That(Field(1, "RestoreBoundsX")).IsEqualTo(string.Empty);

        await Assert.That(Field(2, "Title")).IsEqualTo(string.Empty);
        await Assert.That(Field(2, "Status")).IsEqualTo("Stopped");
        await Assert.That(Field(2, "State")).IsEqualTo("Stopped");
        await Assert.That(Field(2, "Iteration")).IsEqualTo("1");
        await Assert.That(Field(2, "AlwaysOnTop")).IsEqualTo(string.Empty);
        await Assert.That(Field(2, "ThemeName")).IsEqualTo(string.Empty);
        await Assert.That(Field(2, "IsDarkTheme")).IsEqualTo(string.Empty);

        string Field(int record, string name) =>
            records[record][Array.IndexOf(header, name)];
    }

    /// <summary>
    /// Tests that <see cref="TimerReport.ToCsv"/> removes the fraction of a second from the times and time spans
    /// without rounding.
    /// </summary>
    [Test]
    public async Task ToCsvRemovesFractionOfSecondFromTimes()
    {
        // Arrange
        TimeSpan almostOneSecond = TimeSpan.FromTicks(TimeSpan.TicksPerSecond - 1);
        TimerReport.Entry[] entries =
        [
            new(new TimerInfo
            {
                StartTime = new DateTime(2024, 3, 13, 23, 59, 59) + almostOneSecond,
                TimeElapsed = almostOneSecond,
                TimeLeft = new TimeSpan(1, 2, 3, 4) + almostOneSecond,
                TotalTime = (TimeSpan.FromSeconds(1) + almostOneSecond).Negate()
            }, string.Empty)
        ];

        // Act
        List<string[]> records = await ParseCsv(TimerReport.ToCsv(entries));

        // Assert
        string[] header = records[0];

        await Assert.That(Field("StartTime")).IsEqualTo("2024-03-13T23:59:59");
        await Assert.That(Field("TimeElapsed")).IsEqualTo("00:00:00");
        await Assert.That(Field("TimeLeft")).IsEqualTo("1.02:03:04");
        await Assert.That(Field("TotalTime")).IsEqualTo("-00:00:01");

        string Field(string name) =>
            records[1][Array.IndexOf(header, name)];
    }

    #endregion

    #region ToJson

    /// <summary>
    /// Tests that <see cref="TimerReport.ToJson"/> returns the JSON object with the event and event time properties
    /// followed by the timers report fields, where Yes/No values are booleans, numbers are numbers and missing values
    /// are null.
    /// </summary>
    [Test]
    public async Task ToJsonReturnsEventFollowedByReportFields()
    {
        // Arrange
        TimerReport.Entry entry = new(new TimerInfo
        {
            State = TimerState.Running,
            StartTime = new DateTime(2024, 3, 13, 10, 0, 0),
            TotalTime = TimeSpan.FromMinutes(5),
            Iteration = 2,
            Options = new TimerOptionsInfo { Title = "Tea", AlwaysOnTop = true, Opacity = 80 }
        }, "5 minutes left", "Light Red", false);

        // Act
        string actual = TimerReport.ToJson("Expired", new DateTime(2024, 3, 13, 10, 3, 0, 500), entry);

        // Assert
        Dictionary<string, object?> json = ParseJson(actual);
        string[] header = (await ParseCsv(TimerReport.ToCsv([])))[0];

        await Assert.That(json.Keys.ToArray()).IsEquivalentTo(new[] { TimerReport.EventPropertyName, TimerReport.EventTimePropertyName }.Concat(header).ToArray(), CollectionOrdering.Matching);
        await Assert.That(json["Event"]).IsEqualTo("Expired");
        await Assert.That(json["EventTime"]).IsEqualTo("2024-03-13T10:03:00");
        await Assert.That(json["Title"]).IsEqualTo("Tea");
        await Assert.That(json["Status"]).IsEqualTo("5 minutes left");
        await Assert.That(json["State"]).IsEqualTo("Running");
        await Assert.That(json["StartTime"]).IsEqualTo("2024-03-13T10:00:00");
        await Assert.That(json["EndTime"]).IsNull();
        await Assert.That(json["TotalTime"]).IsEqualTo("00:05:00");
        await Assert.That(json["Iteration"]).IsEqualTo(2);
        await Assert.That((bool)json["AlwaysOnTop"]!).IsTrue();
        await Assert.That((bool)json["LoopTimer"]!).IsFalse();
        await Assert.That(json["Opacity"]).IsEqualTo(80);
        await Assert.That(json["ThemeName"]).IsEqualTo("Light Red");
        await Assert.That((bool)json["IsDarkTheme"]!).IsFalse();
        await Assert.That(json["RestoreBoundsX"]).IsNull();
    }

    /// <summary>
    /// Tests that <see cref="TimerReport.ToJson"/> escapes the characters JSON requires to escape and the characters
    /// special to the command processor, the JSON is ASCII only, and the values round-trip.
    /// </summary>
    [Test]
    public async Task ToJsonEscapesSpecialCharacters()
    {
        // Arrange
        const string title = "a&b|c<d>e^f%g!h\"i\\j\r\n\t\u0001 \u007f\u00C9\u65E5\U0001F600~";
        TimerReport.Entry entry = new(new TimerInfo { Options = new TimerOptionsInfo { Title = title } }, string.Empty);

        // Act
        string actual = TimerReport.ToJson("Started", DateTime.Now, entry);

        // Assert
        await Assert.That(actual.All(static c => c is >= ' ' and <= '~')).IsTrue().Because(actual);
        await Assert.That(actual.IndexOfAny(['&', '|', '<', '>', '^', '%', '!'])).IsEqualTo(-1);
        await Assert.That(actual.Contains(@"""a\u0026b\u007cc\u003cd\u003ee\u005ef\u0025g\u0021h\u0022i\\j\r\n\t\u0001 \u007f\u00c9\u65e5\ud83d\ude00~""")).IsTrue().Because(actual);
        await Assert.That(ParseJson(actual)["Title"]).IsEqualTo(title);
    }

    #endregion

    #region Save

    /// <summary>
    /// Tests that <see cref="TimerReport.Save"/> saves the timers report as UTF-8 without the byte order mark.
    /// </summary>
    [Test]
    public async Task SaveWritesUtf8WithoutByteOrderMark()
    {
        // Arrange
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{TimerReport.FileExtension}");
        TimerReport.Entry[] entries = [new(new TimerInfo(), "\u23F9 \u00B7 \u00C9t\u00E9")];

        try
        {
            // Act
            TimerReport.Save(path, entries);

            // Assert
            byte[] bytes = File.ReadAllBytes(path);

            await Assert.That(bytes.Take(3).SequenceEqual(Encoding.UTF8.GetPreamble())).IsFalse();
            await Assert.That(new UTF8Encoding(false, true).GetString(bytes)).IsEqualTo(TimerReport.ToCsv(entries));
        }
        finally
        {
            File.Delete(path);
        }
    }

    #endregion

    /// <summary>
    /// Parses the JSON object.
    /// </summary>
    /// <param name="json">The JSON object.</param>
    /// <returns>The JSON object properties.</returns>
    private static Dictionary<string, object?> ParseJson(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!.ToDictionary(
            static property => property.Key,
            static property => property.Value.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number => property.Value.TryGetInt32(out int number) ? number : (object)property.Value.GetDecimal(),
                _ => throw new NotSupportedException($"{property.Value.ValueKind} is not supported.")
            });

    /// <summary>
    /// Parses the CSV strictly according to RFC 4180: each record must end with CRLF, and each field containing a
    /// comma, double quote, CR or LF must be enclosed in double quotes with each double quote doubled.
    /// </summary>
    /// <param name="csv">The CSV.</param>
    /// <returns>The records.</returns>
    private static async Task<List<string[]>> ParseCsv(string csv)
    {
        List<string[]> records = [];
        List<string> fields = [];
        StringBuilder field = new();
        int i = 0;

        while (i < csv.Length)
        {
            if (csv[i] == '"')
            {
                for (i++; ; i++)
                {
                    await Assert.That(i < csv.Length).IsTrue().Because("Unterminated escaped field.");

                    if (csv[i] != '"')
                    {
                        field.Append(csv[i]);
                    }
                    else if (i + 1 < csv.Length && csv[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        i++;
                        break;
                    }
                }
            }
            else
            {
                while (i < csv.Length && csv[i] is not (',' or '"' or '\r' or '\n'))
                {
                    field.Append(csv[i++]);
                }
            }

            fields.Add(field.ToString());
            field.Clear();

            if (i < csv.Length && csv[i] == ',')
            {
                i++;
                continue;
            }

            await Assert.That(i + 1 < csv.Length && csv[i] == '\r' && csv[i + 1] == '\n').IsTrue().Because($"CRLF expected at {i}.");

            i += 2;
            records.Add([..fields]);
            fields.Clear();
        }

        return records;
    }
}
