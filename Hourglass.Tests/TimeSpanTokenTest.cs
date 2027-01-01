// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TimeSpanTokenTest.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Globalization;
using System.Threading.Tasks;

using Hourglass.Parsing;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="TimeSpanToken"/> class.
/// </summary>
public sealed class TimeSpanTokenTest
{
    #region Parse Invalid Input

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="ArgumentNullException"/> for <see langword="null"/> input.
    /// </summary>
    [Test]
    public async Task ParseWithNullInputThrowsArgumentNullException()
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => TimeSpanToken.Parser.Instance.Parse(null /* str */, provider)).ThrowsExactly<ArgumentNullException>();
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="FormatException"/> for <see cref="string.Empty"/> input.
    /// </summary>
    [Test]
    public async Task ParseWithEmptyInputThrowsFormatException()
    {
        // Arrange
        string str = string.Empty;
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => TimeSpanToken.Parser.Instance.Parse(str, provider)).ThrowsExactly<FormatException>();
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="FormatException"/> for a garbage string input.
    /// </summary>
    [Test]
    public async Task ParseWithGarbageInputThrowsFormatException()
    {
        // Arrange
        string str = "garbage";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => TimeSpanToken.Parser.Instance.Parse(str, provider)).ThrowsExactly<FormatException>();
    }

    #endregion

    #region Parse Minutes Only

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 0 seconds for
    /// <c>"0"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0InputReturns0Seconds()
    {
        // Arrange
        string str = "0";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 5 minutes for
    /// <c>"5"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith5InputReturns5Minutes()
    {
        // Arrange
        string str = "5";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 90 minutes for
    /// <c>"90"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith90InputReturns90Minutes()
    {
        // Arrange
        string str = "90";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 90);
    }

    #endregion

    #region Parse Short Form

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// for <c>"15 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Space30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// for <c>"15.30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Dot30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// for <c>"15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Colon30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes 30
    /// seconds for <c>"72 15 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Space15Space30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72 15 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes 30
    /// seconds for <c>"72:15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Dot15Dot30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72.15.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes 30
    /// seconds for <c>"72:15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Colon15Colon30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72:15:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days 72 hours 15
    /// minutes 30 seconds for <c>"38 72 15 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Space72Space15Space30InputReturns38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "38 72 15 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days 72 hours 15
    /// minutes 30 seconds for <c>"38.72.15.30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Dot72Dot15Dot30InputReturns38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "38.72.15.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days 72 hours 15
    /// minutes 30 seconds for <c>"38:72:15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Colon72Colon15Colon30InputReturns38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "38:72:15:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months 38 days 72
    /// hours 15 minutes 30 seconds for <c>"94 38 72 15 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Space38Space72Space15Space30InputReturns94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "94 38 72 15 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months 38 days 72
    /// hours 15 minutes 30 seconds for <c>"94.38.72.15.30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Dot38Dot72Dot15Dot30InputReturns94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "94.38.72.15.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months 38 days 72
    /// hours 15 minutes 30 seconds for <c>"94:38:72:15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Colon38Colon72Colon15Colon30InputReturns94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "94:38:72:15:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years 94 months 38
    /// days 72 hours 15 minutes 30 seconds for <c>"21 94 38 72 15 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Space94Space38Space72Space15Space30InputReturns21Years94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "21 94 38 72 15 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years 94 months 38
    /// days 72 hours 15 minutes 30 seconds for <c>"21.94.38.72.15.30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Dot94Dot38Dot72Dot15Dot30InputReturns21Years94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "21.94.38.72.15.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years 94 months 38
    /// days 72 hours 15 minutes 30 seconds for <c>"21:94:38:72:15:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Colon94Colon38Colon72Colon15Colon30InputReturns21Years94Months38Days72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "21:94:38:72:15:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21, expectedMonths: 94, expectedDays: 38, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    #endregion

    #region Parse Long Form (One Unit)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30 seconds with
    /// <c>"30s"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30SInputReturns30Seconds()
    {
        // Arrange
        string str = "30s";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30 seconds with
    /// <c>"30sec"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30SecInputReturns30Seconds()
    {
        // Arrange
        string str = "30sec";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30 seconds with <c>"30
    /// seconds"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30SecondsInputReturns30Seconds()
    {
        // Arrange
        string str = "30 seconds";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes with
    /// <c>"15m"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15MInputReturns15Minutes()
    {
        // Arrange
        string str = "15m";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes with
    /// <c>"15min"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15MinInputReturns15Minutes()
    {
        // Arrange
        string str = "15min";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes with <c>"15
    /// minutes"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15MinutesInputReturns15Minutes()
    {
        // Arrange
        string str = "15 minutes";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours with
    /// <c>"72h"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72HInputReturns72Hours()
    {
        // Arrange
        string str = "72h";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours with
    /// <c>"72hr"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72HrInputReturns72Hours()
    {
        // Arrange
        string str = "72hr";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours with <c>"72
    /// hours"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72HoursInputReturns72Hours()
    {
        // Arrange
        string str = "72 hours";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days with
    /// <c>"38d"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38DInputReturns38Days()
    {
        // Arrange
        string str = "38d";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days with
    /// <c>"38dy"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38DyInputReturns38Days()
    {
        // Arrange
        string str = "38dy";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38 days with <c>"38
    /// days"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38DaysInputReturns38Days()
    {
        // Arrange
        string str = "38 days";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54 weeks with
    /// <c>"54w"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54WInputReturns54Weeks()
    {
        // Arrange
        string str = "54w";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54 weeks with
    /// <c>"54wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54WkInputReturns54Weeks()
    {
        // Arrange
        string str = "54wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54 weeks with <c>"54
    /// weeks"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54WeeksInputReturns54Weeks()
    {
        // Arrange
        string str = "54 weeks";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months with
    /// <c>"94mo"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94MoInputReturns94Months()
    {
        // Arrange
        string str = "94mo";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months with
    /// <c>"94mon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94MonInputReturns94Months()
    {
        // Arrange
        string str = "94mon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94 months with <c>"94
    /// months"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94MonthsInputReturns94Months()
    {
        // Arrange
        string str = "94 months";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years with
    /// <c>"21y"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21YInputReturns21Years()
    {
        // Arrange
        string str = "21y";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years with
    /// <c>"21yr"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21YrInputReturns21Years()
    {
        // Arrange
        string str = "21yr";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21 years with <c>"21
    /// years"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21YearsInputReturns21Years()
    {
        // Arrange
        string str = "21 years";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21);
    }

    #endregion

    #region Parse Long Form (Multiple Units)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15m30s"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15M30SInputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15m30s";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15min 30sec"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Min30SecInputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15min 30sec";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15 minutes 30 seconds"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Minutes30SecondsInputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15 minutes 30 seconds";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72h15m"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72H15MInputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72h15m";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72hr 15min"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hr15MinInputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72hr 15min";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72 hours 15 minutes"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hours15MinutesInputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72 hours 15 minutes";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72h15m30s"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72H15M30SInputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72h15m30s";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72hr 15min 30sec"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hr15Min30SecInputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72hr 15min 30sec";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72 hours 15 minutes 30 seconds"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hours15Minutes30SecondsInputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72 hours 15 minutes 30 seconds";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    #endregion

    #region Parse Long Form (Inferred Units)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15m30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15M30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15m30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15min 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Min30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15min 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15 minutes 30 seconds
    /// with <c>"15 minutes 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Minutes30InputReturns15Minutes30Seconds()
    {
        // Arrange
        string str = "15 minutes 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72h15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72H15InputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72h15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72hr 15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hr15InputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72hr 15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// with <c>"72 hours 15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hours15InputReturns72Hours15Minutes()
    {
        // Arrange
        string str = "72 hours 15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72h15m30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72H15M30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72h15m30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72hr 15min 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hr15Min30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72hr 15min 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72 hours 15 minutes
    /// 30 seconds with <c>"72 hours 15 minutes 30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Hours15Minutes30InputReturns72Hours15Minutes30Seconds()
    {
        // Arrange
        string str = "72 hours 15 minutes 30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72, expectedMinutes: 15, expectedSeconds: 30);
    }

    #endregion

    #region Parse Long Form (Fractional Units)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30.5 seconds with
    /// <c>"30.5s"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30Point5SInputReturns30Seconds()
    {
        // Arrange
        string str = "30.5s";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30.5 seconds with
    /// <c>"30.5sec"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30Point5SecInputReturns30Seconds()
    {
        // Arrange
        string str = "30.5sec";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 30.5 seconds with
    /// <c>"30.5 seconds"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith30Point5SecondsInputReturns30Seconds()
    {
        // Arrange
        string str = "30.5 seconds";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedSeconds: 30.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15.5 minutes with
    /// <c>"15.5m"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Point5MInputReturns15Minutes()
    {
        // Arrange
        string str = "15.5m";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15.5 minutes with
    /// <c>"15.5min"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Point5MinInputReturns15Minutes()
    {
        // Arrange
        string str = "15.5min";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 15.5 minutes with
    /// <c>"15.5 minutes"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15Point5MinutesInputReturns15Minutes()
    {
        // Arrange
        string str = "15.5 minutes";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMinutes: 15.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72.5 hours with
    /// <c>"72.5h"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Point5HInputReturns72Hours()
    {
        // Arrange
        string str = "72.5h";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72.5 hours with
    /// <c>"72.5hr"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Point5HrInputReturns72Hours()
    {
        // Arrange
        string str = "72.5hr";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 72.5 hours with
    /// <c>"72.5 hours"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith72Point5HoursInputReturns72Hours()
    {
        // Arrange
        string str = "72.5 hours";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedHours: 72.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38.5 days with
    /// <c>"38.5d"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Point5DInputReturns38Days()
    {
        // Arrange
        string str = "38.5d";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38.5 days with
    /// <c>"38.5dy"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Point5DyInputReturns38Days()
    {
        // Arrange
        string str = "38.5dy";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 38.5 days with
    /// <c>"38.5 days"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith38Point5DaysInputReturns38Days()
    {
        // Arrange
        string str = "38.5 days";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedDays: 38.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54.5 weeks with
    /// <c>"54.5w"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54Point5WInputReturns54Weeks()
    {
        // Arrange
        string str = "54.5w";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54.5 weeks with
    /// <c>"5.54wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54Point5WkInputReturns54Weeks()
    {
        // Arrange
        string str = "54.5wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 54.5 weeks with
    /// <c>"54.5 weeks"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith54Point5WeeksInputReturns54Weeks()
    {
        // Arrange
        string str = "54.5 weeks";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedWeeks: 54.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94.5 months with
    /// <c>"94.5mo"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Point5MoInputReturns94Months()
    {
        // Arrange
        string str = "94.5mo";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94.5 months with
    /// <c>"94.5mon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Point5MonInputReturns94Months()
    {
        // Arrange
        string str = "94.5mon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 94.5 months with
    /// <c>"94.5 months"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith94Point5MonthsInputReturns94Months()
    {
        // Arrange
        string str = "94.5 months";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedMonths: 94.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21.5 years with
    /// <c>"21.5y"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Point5YInputReturns21Years()
    {
        // Arrange
        string str = "21.5y";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21.5 years with
    /// <c>"21.5yr"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Point5YrInputReturns21Years()
    {
        // Arrange
        string str = "21.5yr";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21.5);
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 21.5 years with
    /// <c>"21.5 years"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21Point5YearsInputReturns21Years()
    {
        // Arrange
        string str = "21.5 years";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears: 21.5);
    }

    #endregion

    #region Get End Time (Integer Units)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 12:00:05 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 seconds and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5SecondsAnd20150101At000000Returns20150101At000005()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Seconds = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 0, 0, 5));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 12:05:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 minutes and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5MinutesAnd20150101At000000Returns20150101At000500()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Minutes = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 0, 5, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 05:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 hours and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5HoursAnd20150101At000000Returns20150101At050000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Hours = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 5, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 6, 2015 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 days and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5DaysAnd20150101At000000Returns20150106At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Days = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 6, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns February 5, 2015 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 weeks and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5WeeksAnd20150101At000000Returns20150205At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Weeks = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 2, 5, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns June 1, 2015 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 months and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5MonthsAnd20150101At000000Returns20150601At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Months = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 6, 1, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2020 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 5 years and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith5YearsAnd20150101At000000Returns20200101At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Years = 5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2020, 1, 1, 0, 0, 0));
    }

    #endregion

    #region Get End Time (Fractional Units)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 12:00:01.500 a.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 seconds and start time of January 1, 2015 at 12:00:00.00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5SecondsAnd20150101At000000000Returns20150101At000001500()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Seconds = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 0, 0, 1, 500));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 12:01:30 a.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 minutes and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5MinutesAnd20150101At000000Returns20150101At000130()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Minutes = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 0, 1, 30));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 1, 2015 at 01:30:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 hours and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5HoursAnd20150101At000000Returns20150101At013000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Hours = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 1, 30, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 2, 2015 at 12:00:00 p.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 days and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5DaysAnd20150101At000000Returns20150102At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Days = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 2, 12, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns January 11, 2015 at 12:00:00 p.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 weeks and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5WeeksAnd20150101At000000Returns20150111At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Weeks = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 11, 12, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns February 15, 2015 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 months and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5MonthsAnd20150101At000000Returns20150215At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Months = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 2, 15, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.GetEndTime"/> returns July 1, 2016 at 12:00:00 a.m. for a <see
    /// cref="TimeSpanToken"/> for 1.5 years and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith1Point5YearsAnd20150101At000000Returns20160701At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        TimeSpanToken timeSpanToken = new() { Years = 1.5 };

        // Act
        DateTime endTime = timeSpanToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2016, 7, 1, 0, 0, 0));
    }

    #endregion

    #region Parse Bare Units (No Number)

    /// <summary>
    /// Tests that <see cref="TimeSpanToken.Parser.Parse(string,IFormatProvider)"/> returns 1 of the expected
    /// unit for a bare unit word input (no leading number).
    /// </summary>
    [Test]
    [Arguments("s",0, 0, 0, 0, 0, 0, 1, DisplayName = "s → 1 second")]
    [Arguments("sec",     0, 0, 0, 0, 0, 0, 1, DisplayName = "sec → 1 second")]
    [Arguments("secs",    0, 0, 0, 0, 0, 0, 1, DisplayName = "secs → 1 second")]
    [Arguments("second",  0, 0, 0, 0, 0, 0, 1, DisplayName = "second → 1 second")]
    [Arguments("seconds", 0, 0, 0, 0, 0, 0, 1, DisplayName = "seconds → 1 second")]
    [Arguments("m",       0, 0, 0, 0, 0, 1, 0, DisplayName = "m → 1 minute")]
    [Arguments("min",     0, 0, 0, 0, 0, 1, 0, DisplayName = "min → 1 minute")]
    [Arguments("mins",    0, 0, 0, 0, 0, 1, 0, DisplayName = "mins → 1 minute")]
    [Arguments("minute",  0, 0, 0, 0, 0, 1, 0, DisplayName = "minute → 1 minute")]
    [Arguments("minutes", 0, 0, 0, 0, 0, 1, 0, DisplayName = "minutes → 1 minute")]
    [Arguments("h",       0, 0, 0, 0, 1, 0, 0, DisplayName = "h → 1 hour")]
    [Arguments("hr",      0, 0, 0, 0, 1, 0, 0, DisplayName = "hr → 1 hour")]
    [Arguments("hrs",     0, 0, 0, 0, 1, 0, 0, DisplayName = "hrs → 1 hour")]
    [Arguments("hour",    0, 0, 0, 0, 1, 0, 0, DisplayName = "hour → 1 hour")]
    [Arguments("hours",   0, 0, 0, 0, 1, 0, 0, DisplayName = "hours → 1 hour")]
    [Arguments("d",       0, 0, 0, 1, 0, 0, 0, DisplayName = "d → 1 day")]
    [Arguments("dy",      0, 0, 0, 1, 0, 0, 0, DisplayName = "dy → 1 day")]
    [Arguments("dys",     0, 0, 0, 1, 0, 0, 0, DisplayName = "dys → 1 day")]
    [Arguments("day",     0, 0, 0, 1, 0, 0, 0, DisplayName = "day → 1 day")]
    [Arguments("days",    0, 0, 0, 1, 0, 0, 0, DisplayName = "days → 1 day")]
    [Arguments("w",       0, 0, 1, 0, 0, 0, 0, DisplayName = "w → 1 week")]
    [Arguments("wk",      0, 0, 1, 0, 0, 0, 0, DisplayName = "wk → 1 week")]
    [Arguments("wks",     0, 0, 1, 0, 0, 0, 0, DisplayName = "wks → 1 week")]
    [Arguments("week",    0, 0, 1, 0, 0, 0, 0, DisplayName = "week → 1 week")]
    [Arguments("weeks",   0, 0, 1, 0, 0, 0, 0, DisplayName = "weeks → 1 week")]
    [Arguments("mo",      0, 1, 0, 0, 0, 0, 0, DisplayName = "mo → 1 month")]
    [Arguments("mos",     0, 1, 0, 0, 0, 0, 0, DisplayName = "mos → 1 month")]
    [Arguments("mon",     0, 1, 0, 0, 0, 0, 0, DisplayName = "mon → 1 month")]
    [Arguments("mons",    0, 1, 0, 0, 0, 0, 0, DisplayName = "mons → 1 month")]
    [Arguments("month",   0, 1, 0, 0, 0, 0, 0, DisplayName = "month → 1 month")]
    [Arguments("months",  0, 1, 0, 0, 0, 0, 0, DisplayName = "months → 1 month")]
    [Arguments("y",       1, 0, 0, 0, 0, 0, 0, DisplayName = "y → 1 year")]
    [Arguments("yr",      1, 0, 0, 0, 0, 0, 0, DisplayName = "yr → 1 year")]
    [Arguments("yrs",     1, 0, 0, 0, 0, 0, 0, DisplayName = "yrs → 1 year")]
    [Arguments("year",    1, 0, 0, 0, 0, 0, 0, DisplayName = "year → 1 year")]
    [Arguments("years",   1, 0, 0, 0, 0, 0, 0, DisplayName = "years → 1 year")]
    public async Task ParseWithBareUnitReturns1OfThatUnit(string str, double expectedYears, double expectedMonths, double expectedWeeks, double expectedDays, double expectedHours, double expectedMinutes, double expectedSeconds)
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = TimeSpanToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(actual, expectedYears, expectedMonths, expectedWeeks, expectedDays, expectedHours, expectedMinutes, expectedSeconds);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Asserts that a <see cref="TimerStartToken"/> is an instance of the <see cref="TimeSpanToken"/> class and
    /// that its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimerStartToken"/>.</param>
    /// <param name="expectedYears">The expected years.</param>
    /// <param name="expectedMonths">The expected months.</param>
    /// <param name="expectedWeeks">The expected weeks.</param>
    /// <param name="expectedDays">The expected days.</param>
    /// <param name="expectedHours">The expected hours.</param>
    /// <param name="expectedMinutes">The expected minutes.</param>
    /// <param name="expectedSeconds">The expected seconds.</param>
    private static async Task AssertAreEqual(TimerStartToken actual, double expectedYears = 0, double expectedMonths = 0, double expectedWeeks = 0, double expectedDays = 0, double expectedHours = 0, double expectedMinutes = 0, double expectedSeconds = 0)
    {
        await Assert.That(actual).IsNotNull();
        await Assert.That(actual.GetType()).IsEqualTo(typeof(TimeSpanToken));
        await Assert.That(((TimeSpanToken)actual).Years).IsEqualTo(expectedYears);
        await Assert.That(((TimeSpanToken)actual).Months).IsEqualTo(expectedMonths);
        await Assert.That(((TimeSpanToken)actual).Weeks).IsEqualTo(expectedWeeks);
        await Assert.That(((TimeSpanToken)actual).Days).IsEqualTo(expectedDays);
        await Assert.That(((TimeSpanToken)actual).Hours).IsEqualTo(expectedHours);
        await Assert.That(((TimeSpanToken)actual).Minutes).IsEqualTo(expectedMinutes);
        await Assert.That(((TimeSpanToken)actual).Seconds).IsEqualTo(expectedSeconds);
    }

    #endregion
}

