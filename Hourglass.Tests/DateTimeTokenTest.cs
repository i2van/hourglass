// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateTimeTokenTest.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Serialization;

using Hourglass.Parsing;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="DateTimeToken"/> class.
/// </summary>
public sealed class DateTimeTokenTest
{
    #region Parse Invalid Input

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="ArgumentNullException"/> for <see langword="null"/> input.
    /// </summary>
    [Test]
    public async Task ParseWithNullInputThrowsArgumentNullException()
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => DateTimeToken.Parser.Instance.Parse(null /* str */, provider)).ThrowsExactly<ArgumentNullException>();
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="FormatException"/> for <see cref="string.Empty"/> input.
    /// </summary>
    [Test]
    public async Task ParseWithEmptyInputThrowsFormatException()
    {
        // Arrange
        string str = string.Empty;
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => DateTimeToken.Parser.Instance.Parse(str, provider)).ThrowsExactly<FormatException>();
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="FormatException"/> for a garbage string input.
    /// </summary>
    [Test]
    public async Task ParseWithGarbageInputThrowsFormatException()
    {
        // Arrange
        string str = "garbage";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => DateTimeToken.Parser.Instance.Parse(str, provider)).ThrowsExactly<FormatException>();
    }

    #endregion

    #region Parse Day of Week (Next)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"mon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMonInputReturnsNextMonday()
    {
        // Arrange
        string str = "mon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"Monday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMondayInputReturnsNextMonday()
    {
        // Arrange
        string str = "Monday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"next mon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextMonInputReturnsNextMonday()
    {
        // Arrange
        string str = "next mon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"next Monday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextMondayInputReturnsNextMonday()
    {
        // Arrange
        string str = "next Monday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"this mon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisMonInputReturnsNextMonday()
    {
        // Arrange
        string str = "this mon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Monday with
    /// <c>"this Monday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisMondayInputReturnsNextMonday()
    {
        // Arrange
        string str = "this Monday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"tue"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTueInputReturnsNextTuesday()
    {
        // Arrange
        string str = "tue";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"Tuesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTuesdayInputReturnsNextTuesday()
    {
        // Arrange
        string str = "Tuesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"next tue"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextTueInputReturnsNextTuesday()
    {
        // Arrange
        string str = "next tue";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"next Tuesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextTuesdayInputReturnsNextTuesday()
    {
        // Arrange
        string str = "next Tuesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"this tue"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisTueInputReturnsNextTuesday()
    {
        // Arrange
        string str = "this tue";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Tuesday with
    /// <c>"this Tuesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisTuesdayInputReturnsNextTuesday()
    {
        // Arrange
        string str = "this Tuesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"wed"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWedInputReturnsNextWednesday()
    {
        // Arrange
        string str = "wed";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"Wednesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWednesdayInputReturnsNextWednesday()
    {
        // Arrange
        string str = "Wednesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"next wed"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextWedInputReturnsNextWednesday()
    {
        // Arrange
        string str = "next wed";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"next Wednesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextWednesdayInputReturnsNextWednesday()
    {
        // Arrange
        string str = "next Wednesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"this wed"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisWedInputReturnsNextWednesday()
    {
        // Arrange
        string str = "this wed";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Wednesday with
    /// <c>"this Wednesday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisWednesdayInputReturnsNextWednesday()
    {
        // Arrange
        string str = "this Wednesday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"thu"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThuInputReturnsNextThursday()
    {
        // Arrange
        string str = "thu";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"Thursday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThursdayInputReturnsNextThursday()
    {
        // Arrange
        string str = "Thursday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"next thu"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextThuInputReturnsNextThursday()
    {
        // Arrange
        string str = "next thu";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"next Thursday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextThursdayInputReturnsNextThursday()
    {
        // Arrange
        string str = "next Thursday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"this thu"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisThuInputReturnsNextThursday()
    {
        // Arrange
        string str = "this thu";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Thursday with
    /// <c>"this Thursday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisThursdayInputReturnsNextThursday()
    {
        // Arrange
        string str = "this Thursday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"fri"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriInputReturnsNextFriday()
    {
        // Arrange
        string str = "fri";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayInputReturnsNextFriday()
    {
        // Arrange
        string str = "Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"next fri"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextFriInputReturnsNextFriday()
    {
        // Arrange
        string str = "next fri";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"next Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextFridayInputReturnsNextFriday()
    {
        // Arrange
        string str = "next Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"this fri"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisFriInputReturnsNextFriday()
    {
        // Arrange
        string str = "this fri";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday with
    /// <c>"this Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisFridayInputReturnsNextFriday()
    {
        // Arrange
        string str = "this Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"sat"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSatInputReturnsNextSaturday()
    {
        // Arrange
        string str = "sat";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"Saturday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSaturdayInputReturnsNextSaturday()
    {
        // Arrange
        string str = "Saturday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"next sat"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextSatInputReturnsNextSaturday()
    {
        // Arrange
        string str = "next sat";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"next Saturday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextSaturdayInputReturnsNextSaturday()
    {
        // Arrange
        string str = "next Saturday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"this sat"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisSatInputReturnsNextSaturday()
    {
        // Arrange
        string str = "this sat";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Saturday with
    /// <c>"this Saturday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisSaturdayInputReturnsNextSaturday()
    {
        // Arrange
        string str = "this Saturday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"sun"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSunInputReturnsNextSunday()
    {
        // Arrange
        string str = "sun";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"Sunday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSundayInputReturnsNextSunday()
    {
        // Arrange
        string str = "Sunday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"next sun"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextSunInputReturnsNextSunday()
    {
        // Arrange
        string str = "next sun";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"next Sunday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNextSundayInputReturnsNextSunday()
    {
        // Arrange
        string str = "next Sunday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"this sun"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisSunInputReturnsNextSunday()
    {
        // Arrange
        string str = "this sun";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Sunday with
    /// <c>"this Sunday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThisSundayInputReturnsNextSunday()
    {
        // Arrange
        string str = "this Sunday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.Next);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day of Week (After Next)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday after next with
    /// <c>"mon next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMonNextInputReturnsMondayAfterNext()
    {
        // Arrange
        string str = "mon next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday after next with
    /// <c>"Monday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMondayNextInputReturnsMondayAfterNext()
    {
        // Arrange
        string str = "Monday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday after next with
    /// <c>"mon after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMonAfterNextInputReturnsMondayAfterNext()
    {
        // Arrange
        string str = "mon after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday after next with
    /// <c>"Monday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMondayAfterNextInputReturnsMondayAfterNext()
    {
        // Arrange
        string str = "Monday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday after next with
    /// <c>"tue next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTueNextInputReturnsTuesdayAfterNext()
    {
        // Arrange
        string str = "tue next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday after next with
    /// <c>"Tuesday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTuesdayNextInputReturnsTuesdayAfterNext()
    {
        // Arrange
        string str = "Tuesday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday after next with
    /// <c>"tue after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTueAfterNextInputReturnsTuesdayAfterNext()
    {
        // Arrange
        string str = "tue after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday after next with
    /// <c>"Tuesday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTuesdayAfterNextInputReturnsTuesdayAfterNext()
    {
        // Arrange
        string str = "Tuesday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday after next with
    /// <c>"wed next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWedNextInputReturnsWednesdayAfterNext()
    {
        // Arrange
        string str = "wed next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday after next with
    /// <c>"Wednesday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWednesdayNextInputReturnsWednesdayAfterNext()
    {
        // Arrange
        string str = "Wednesday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday after next with
    /// <c>"wed after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWedAfterNextInputReturnsWednesdayAfterNext()
    {
        // Arrange
        string str = "wed after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday after next with
    /// <c>"Wednesday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWednesdayAfterNextInputReturnsWednesdayAfterNext()
    {
        // Arrange
        string str = "Wednesday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday after next with
    /// <c>"thu next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThuNextInputReturnsThursdayAfterNext()
    {
        // Arrange
        string str = "thu next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday after next with
    /// <c>"Thursday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThursdayNextInputReturnsThursdayAfterNext()
    {
        // Arrange
        string str = "Thursday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday after next with
    /// <c>"thu after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThuAfterNextInputReturnsThursdayAfterNext()
    {
        // Arrange
        string str = "thu after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday after next with
    /// <c>"Thursday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThursdayAfterNextInputReturnsThursdayAfterNext()
    {
        // Arrange
        string str = "Thursday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday after next with
    /// <c>"fri next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriNextInputReturnsFridayAfterNext()
    {
        // Arrange
        string str = "fri next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday after next with
    /// <c>"Friday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayNextInputReturnsFridayAfterNext()
    {
        // Arrange
        string str = "Friday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday after next with
    /// <c>"fri after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriAfterNextInputReturnsFridayAfterNext()
    {
        // Arrange
        string str = "fri after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday after next with
    /// <c>"Friday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayAfterNextInputReturnsFridayAfterNext()
    {
        // Arrange
        string str = "Friday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday after next with
    /// <c>"sat next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSatNextInputReturnsSaturdayAfterNext()
    {
        // Arrange
        string str = "sat next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday after next with
    /// <c>"Saturday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSaturdayNextInputReturnsSaturdayAfterNext()
    {
        // Arrange
        string str = "Saturday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday after next with
    /// <c>"sat after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSatAfterNextInputReturnsSaturdayAfterNext()
    {
        // Arrange
        string str = "sat after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday after next with
    /// <c>"Saturday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSaturdayAfterNextInputReturnsSaturdayAfterNext()
    {
        // Arrange
        string str = "Saturday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday after next with
    /// <c>"sun next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSunNextInputReturnsSundayAfterNext()
    {
        // Arrange
        string str = "sun next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday after next with
    /// <c>"Sunday next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSundayNextInputReturnsSundayAfterNext()
    {
        // Arrange
        string str = "Sunday next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday after next with
    /// <c>"sun after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSunAfterNextInputReturnsSundayAfterNext()
    {
        // Arrange
        string str = "sun after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday after next with
    /// <c>"Sunday after next"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSundayAfterNextInputReturnsSundayAfterNext()
    {
        // Arrange
        string str = "Sunday after next";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.AfterNext);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day of Week (After Next)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday next week with
    /// <c>"mon next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMonNextWkInputReturnsMondayNextWeek()
    {
        // Arrange
        string str = "mon next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday next week with
    /// <c>"Monday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMondayNextWkInputReturnsMondayNextWeek()
    {
        // Arrange
        string str = "Monday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday next week with
    /// <c>"mon next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMonNextWeekInputReturnsMondayNextWeek()
    {
        // Arrange
        string str = "mon next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Monday next week with
    /// <c>"Monday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMondayNextWeekInputReturnsMondayNextWeek()
    {
        // Arrange
        string str = "Monday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Monday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday next week with
    /// <c>"tue next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTueNextWkInputReturnsTuesdayNextWeek()
    {
        // Arrange
        string str = "tue next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday next week with
    /// <c>"Tuesday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTuesdayNextWkInputReturnsTuesdayNextWeek()
    {
        // Arrange
        string str = "Tuesday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday next week with
    /// <c>"tue next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTueNextWeekInputReturnsTuesdayNextWeek()
    {
        // Arrange
        string str = "tue next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Tuesday next week with
    /// <c>"Tuesday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTuesdayNextWeekInputReturnsTuesdayNextWeek()
    {
        // Arrange
        string str = "Tuesday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Tuesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday next week with
    /// <c>"wed next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWedNextWkInputReturnsWednesdayNextWeek()
    {
        // Arrange
        string str = "wed next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday next week with
    /// <c>"Wednesday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWednesdayNextWkInputReturnsWednesdayNextWeek()
    {
        // Arrange
        string str = "Wednesday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday next week with
    /// <c>"wed next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWedNextWeekInputReturnsWednesdayNextWeek()
    {
        // Arrange
        string str = "wed next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Wednesday next week with
    /// <c>"Wednesday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithWednesdayNextWeekInputReturnsWednesdayNextWeek()
    {
        // Arrange
        string str = "Wednesday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Wednesday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday next week with
    /// <c>"thu next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThuNextWkInputReturnsThursdayNextWeek()
    {
        // Arrange
        string str = "thu next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday next week with
    /// <c>"Thursday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThursdayNextWkInputReturnsThursdayNextWeek()
    {
        // Arrange
        string str = "Thursday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday next week with
    /// <c>"thu next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThuNextWeekInputReturnsThursdayNextWeek()
    {
        // Arrange
        string str = "thu next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Thursday next week with
    /// <c>"Thursday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThursdayNextWeekInputReturnsThursdayNextWeek()
    {
        // Arrange
        string str = "Thursday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Thursday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday next week with
    /// <c>"fri next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriNextWkInputReturnsFridayNextWeek()
    {
        // Arrange
        string str = "fri next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday next week with
    /// <c>"Friday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayNextWkInputReturnsFridayNextWeek()
    {
        // Arrange
        string str = "Friday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday next week with
    /// <c>"fri next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriNextWeekInputReturnsFridayNextWeek()
    {
        // Arrange
        string str = "fri next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Friday next week with
    /// <c>"Friday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayNextWeekInputReturnsFridayNextWeek()
    {
        // Arrange
        string str = "Friday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Friday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday next week with
    /// <c>"sat next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSatNextWkInputReturnsSaturdayNextWeek()
    {
        // Arrange
        string str = "sat next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday next week with
    /// <c>"Saturday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSaturdayNextWkInputReturnsSaturdayNextWeek()
    {
        // Arrange
        string str = "Saturday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday next week with
    /// <c>"sat next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSatNextWeekInputReturnsSaturdayNextWeek()
    {
        // Arrange
        string str = "sat next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Saturday next week with
    /// <c>"Saturday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSaturdayNextWeekInputReturnsSaturdayNextWeek()
    {
        // Arrange
        string str = "Saturday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Saturday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday next week with
    /// <c>"sun next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSunNextWkInputReturnsSundayNextWeek()
    {
        // Arrange
        string str = "sun next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday next week with
    /// <c>"Sunday next wk"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSundayNextWkInputReturnsSundayNextWeek()
    {
        // Arrange
        string str = "Sunday next wk";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday next week with
    /// <c>"sun next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSunNextWeekInputReturnsSundayNextWeek()
    {
        // Arrange
        string str = "sun next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Sunday next week with
    /// <c>"Sunday next week"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSundayNextWeekInputReturnsSundayNextWeek()
    {
        // Arrange
        string str = "Sunday next week";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), DayOfWeek.Sunday, DayOfWeekRelation.NextWeek);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Noon

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonInputReturnsNoon()
    {
        // Arrange
        string str = "noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12NoonInputReturnsNoon()
    {
        // Arrange
        string str = "12noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12SpaceNoonInputReturnsNoon()
    {
        // Arrange
        string str = "12 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12.00noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00NoonInputReturnsNoon()
    {
        // Arrange
        string str = "12.00noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12.00 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00SpaceNoonInputReturnsNoon()
    {
        // Arrange
        string str = "12.00 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12:00noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00NoonInputReturnsNoon()
    {
        // Arrange
        string str = "12:00noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12:00 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00SpaceNoonInputReturnsNoon()
    {
        // Arrange
        string str = "12:00 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12.00.00noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00NoonInputReturnsNoon()
    {
        // Arrange
        string str = "12.00.00noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12.00.00 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00SpaceNoonInputReturnsNoon()
    {
        // Arrange
        string str = "12.00.00 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns noon with
    /// <c>"12:00:00 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00Colon00SpaceNoonInputReturnsNoon()
    {
        // Arrange
        string str = "12:00:00 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12MiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12 midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12SpaceMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12 midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12.00midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00MiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12.00midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12.00 midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00SpaceMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12.00 midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12:00midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00MiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12:00midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12:00 midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00SpaceMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12:00 midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12.00.00midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00MiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12.00.00midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12.00.00 midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00SpaceMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12.00.00 midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midday with
    /// <c>"12:00:00 midday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00Colon00SpaceMiddayInputReturnsMidday()
    {
        // Arrange
        string str = "12:00:00 midday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    #endregion

    #region Parse Midnight

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12MidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12 midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12SpaceMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12 midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12.00midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00MidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12.00midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12.00 midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00SpaceMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12.00 midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12:00midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00MidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12:00midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12:00 midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00SpaceMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12:00 midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12.00.00midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00MidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12.00.00midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12.00.00 midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Dot00Dot00SpaceMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12.00.00 midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns midnight with
    /// <c>"12:00:00 midnight"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12Colon00Colon00SpaceMidnightInputReturnsMidnight()
    {
        // Arrange
        string str = "12:00:00 midnight";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midnight);
    }

    #endregion

    #region Parse Hour

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 1:00:00 p.m. with
    /// <c>"1"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1InputReturns1Colon00Colon00Pm()
    {
        // Arrange
        string str = "1";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 1);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2InputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 3:00:00 p.m. with
    /// <c>"3"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith3InputReturns3Colon00Colon00Pm()
    {
        // Arrange
        string str = "3";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 3);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 4:00:00 p.m. with
    /// <c>"4"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith4InputReturns4Colon00Colon00Pm()
    {
        // Arrange
        string str = "4";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 4);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 5:00:00 p.m. with
    /// <c>"5"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith5InputReturns5Colon00Colon00Pm()
    {
        // Arrange
        string str = "5";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 5);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 6:00:00 p.m. with
    /// <c>"6"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith6InputReturns6Colon00Colon00Pm()
    {
        // Arrange
        string str = "6";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 6);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 7:00:00 p.m. with
    /// <c>"7"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith7InputReturns7Colon00Colon00Pm()
    {
        // Arrange
        string str = "7";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 7);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 8:00:00 a.m. with
    /// <c>"8"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith8InputReturns8Colon00Colon00Am()
    {
        // Arrange
        string str = "8";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 8);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 9:00:00 a.m. with
    /// <c>"9"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith9InputReturns9Colon00Colon00Am()
    {
        // Arrange
        string str = "9";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 9);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 10:00:00 a.m. with
    /// <c>"10"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith10InputReturns10Colon00Colon00Am()
    {
        // Arrange
        string str = "10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 10);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 11:00:00 a.m. with
    /// <c>"11"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith11InputReturns11Colon00Colon00Am()
    {
        // Arrange
        string str = "11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 11);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 12:00:00 p.m. with
    /// <c>"12"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith12InputReturns12Colon00Colon00Pm()
    {
        // Arrange
        string str = "12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 12);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 1:00:00 p.m. with
    /// <c>"13"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith13InputReturns1Colon00Colon00Pm()
    {
        // Arrange
        string str = "13";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 1);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"14"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14InputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "14";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 3:00:00 p.m. with
    /// <c>"15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith15InputReturns3Colon00Colon00Pm()
    {
        // Arrange
        string str = "15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 3);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 4:00:00 p.m. with
    /// <c>"16"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith16InputReturns4Colon00Colon00Pm()
    {
        // Arrange
        string str = "16";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 4);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 5:00:00 p.m. with
    /// <c>"17"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith17InputReturns5Colon00Colon00Pm()
    {
        // Arrange
        string str = "17";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 5);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 6:00:00 p.m. with
    /// <c>"18"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith18InputReturns6Colon00Colon00Pm()
    {
        // Arrange
        string str = "18";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 6);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 7:00:00 p.m. with
    /// <c>"19"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith19InputReturns7Colon00Colon00Pm()
    {
        // Arrange
        string str = "19";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 7);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 8:00:00 p.m. with
    /// <c>"20"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith20InputReturns8Colon00Colon00Pm()
    {
        // Arrange
        string str = "20";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 8);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 9:00:00 p.m. with
    /// <c>"21"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith21InputReturns9Colon00Colon00Pm()
    {
        // Arrange
        string str = "21";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 9);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 10:00:00 p.m. with
    /// <c>"22"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith22InputReturns10Colon00Colon00Pm()
    {
        // Arrange
        string str = "22";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 10);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 11:00:00 p.m. with
    /// <c>"23"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23InputReturns11Colon00Colon00Pm()
    {
        // Arrange
        string str = "23";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 11);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 1:00:00 a.m. with
    /// <c>"0100"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0100InputReturns1Colon00Colon00Am()
    {
        // Arrange
        string str = "0100";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 1);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"0200"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0200InputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "0200";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 3:00:00 a.m. with
    /// <c>"0300"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0300InputReturns3Colon00Colon00Am()
    {
        // Arrange
        string str = "0300";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 3);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 4:00:00 a.m. with
    /// <c>"0400"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0400InputReturns4Colon00Colon00Am()
    {
        // Arrange
        string str = "0400";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 4);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 5:00:00 a.m. with
    /// <c>"0500"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0500InputReturns5Colon00Colon00Am()
    {
        // Arrange
        string str = "0500";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 5);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 6:00:00 a.m. with
    /// <c>"0600"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0600InputReturns6Colon00Colon00Am()
    {
        // Arrange
        string str = "0600";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 6);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 7:00:00 a.m. with
    /// <c>"0700"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0700InputReturns7Colon00Colon00Am()
    {
        // Arrange
        string str = "0700";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 7);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 8:00:00 a.m. with
    /// <c>"0800"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0800InputReturns8Colon00Colon00Am()
    {
        // Arrange
        string str = "0800";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 8);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 9:00:00 a.m. with
    /// <c>"0900"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith0900InputReturns9Colon00Colon00Am()
    {
        // Arrange
        string str = "0900";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 9);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 10:00:00 a.m. with
    /// <c>"1000"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1000InputReturns10Colon00Colon00Am()
    {
        // Arrange
        string str = "1000";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 10);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 11:00:00 a.m. with
    /// <c>"1100"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1100InputReturns11Colon00Colon00Am()
    {
        // Arrange
        string str = "1100";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 11);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 12:00:00 p.m. with
    /// <c>"1200"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1200InputReturns12Colon00Colon00Pm()
    {
        // Arrange
        string str = "1200";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 12);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 1:00:00 p.m. with
    /// <c>"1300"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1300InputReturns1Colon00Colon00Pm()
    {
        // Arrange
        string str = "1300";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 1);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"1400"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1400InputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "1400";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 3:00:00 p.m. with
    /// <c>"1500"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1500InputReturns3Colon00Colon00Pm()
    {
        // Arrange
        string str = "1500";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 3);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 4:00:00 p.m. with
    /// <c>"1600"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1600InputReturns4Colon00Colon00Pm()
    {
        // Arrange
        string str = "1600";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 4);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 5:00:00 p.m. with
    /// <c>"1700"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1700InputReturns5Colon00Colon00Pm()
    {
        // Arrange
        string str = "1700";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 5);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 6:00:00 p.m. with
    /// <c>"1800"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1800InputReturns6Colon00Colon00Pm()
    {
        // Arrange
        string str = "1800";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 6);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 7:00:00 p.m. with
    /// <c>"1900"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1900InputReturns7Colon00Colon00Pm()
    {
        // Arrange
        string str = "1900";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 7);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 8:00:00 p.m. with
    /// <c>"2000"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2000InputReturns8Colon00Colon00Pm()
    {
        // Arrange
        string str = "2000";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 8);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 9:00:00 p.m. with
    /// <c>"2100"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2100InputReturns9Colon00Colon00Pm()
    {
        // Arrange
        string str = "2100";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 9);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 10:00:00 p.m. with
    /// <c>"2200"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2200InputReturns10Colon00Colon00Pm()
    {
        // Arrange
        string str = "2200";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 10);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 11:00:00 p.m. with
    /// <c>"2300"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2300InputReturns11Colon00Colon00Pm()
    {
        // Arrange
        string str = "2300";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 11);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2AInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2PInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpaceAInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpacePInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2AmInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2PmInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpaceAmInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpacePmInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2ADotMDotInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2PDotMDotInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 a.m. with
    /// <c>"2 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpaceADotMDotInputReturns2Colon00Colon00Am()
    {
        // Arrange
        string str = "2 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:00:00 p.m. with
    /// <c>"2 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2SpacePDotMDotInputReturns2Colon00Colon00Pm()
    {
        // Arrange
        string str = "2 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2);
    }

    #endregion

    #region Parse Hour and Minute

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230InputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230AInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230PInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpaceAInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpacePInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230AmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230PmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpaceAmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpacePmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230ADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230PDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"230 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpaceADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "230 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"230 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith230SpacePDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "230 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30InputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30AInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30PInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpaceAInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpacePInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30AmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30PmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpaceAmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpacePmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30ADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30PDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2.30 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpaceADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2.30 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2.30 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30SpacePDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2.30 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30InputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30AInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30PInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpaceAInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpacePInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30AmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30PmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpaceAmInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpacePmInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30ADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30PDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 a.m. with
    /// <c>"2:30 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpaceADotMDotInputReturns2Colon30Colon00Am()
    {
        // Arrange
        string str = "2:30 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:00 p.m. with
    /// <c>"2:30 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30SpacePDotMDotInputReturns2Colon30Colon00Pm()
    {
        // Arrange
        string str = "2:30 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30);
    }

    #endregion

    #region Parse Hour, Minute, and Second

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015InputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015AInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015PInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpaceAInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpacePInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015AmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015PmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpaceAmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpacePmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015ADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015PDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"23015 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpaceADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "23015 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"23015 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith23015SpacePDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "23015 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15InputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15AInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15PInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpaceAInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpacePInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15AmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15PmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpaceAmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpacePmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15ADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15PDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2.30.15 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpaceADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2.30.15 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2.30.15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Dot30Dot15SpacePDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2.30.15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15InputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Undefined, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15AInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15 a"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpaceAInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15 a";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15 p"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpacePInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15AmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15 am"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpaceAmInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15 am";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15 pm"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpacePmInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 pm";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15ADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 a.m. with
    /// <c>"2:30:15 a.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpaceADotMDotInputReturns2Colon30Colon15Am()
    {
        // Arrange
        string str = "2:30:15 a.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Am, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns 2:30:15 p.m. with
    /// <c>"2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15SpacePDotMDotInputReturns2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertIsEmpty(await GetDateToken(actual));
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    #endregion

    #region Parse Day

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 1 with
    /// <c>"1st"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith1StInputReturnsDay1()
    {
        // Arrange
        string str = "1st";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 1);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 1 with
    /// <c>"the 1st"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThe1StInputReturnsDay1()
    {
        // Arrange
        string str = "the 1st";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 1);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 2 with
    /// <c>"2nd"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2NdInputReturnsDay2()
    {
        // Arrange
        string str = "2nd";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 2 with
    /// <c>"the 2nd"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThe2NdInputReturnsDay2()
    {
        // Arrange
        string str = "the 2nd";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 3 with
    /// <c>"3rd"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith3RdInputReturnsDay3()
    {
        // Arrange
        string str = "3rd";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 3);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 3 with
    /// <c>"the 3rd"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThe3RdInputReturnsDay3()
    {
        // Arrange
        string str = "the 3rd";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 3);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 14 with
    /// <c>"14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThInputReturnsDay14()
    {
        // Arrange
        string str = "14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns day 14 with
    /// <c>"the 14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithThe14ThInputReturnsDay14()
    {
        // Arrange
        string str = "the 14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Month

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns January with
    /// <c>"jan"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJanInputReturnsJanuary()
    {
        // Arrange
        string str = "jan";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 1);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns January with
    /// <c>"January"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJanuaryInputReturnsJanuary()
    {
        // Arrange
        string str = "January";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 1);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February with
    /// <c>"feb"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebInputReturnsFebruary()
    {
        // Arrange
        string str = "feb";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February with
    /// <c>"February"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruaryInputReturnsFebruary()
    {
        // Arrange
        string str = "February";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns March with
    /// <c>"mar"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMarInputReturnsMarch()
    {
        // Arrange
        string str = "mar";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 3);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns March with
    /// <c>"March"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMarchInputReturnsMarch()
    {
        // Arrange
        string str = "March";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 3);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns April with
    /// <c>"apr"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithAprInputReturnsApril()
    {
        // Arrange
        string str = "apr";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 4);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns April with
    /// <c>"April"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithAprilInputReturnsApril()
    {
        // Arrange
        string str = "April";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 4);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns May with
    /// <c>"may"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithMayInputReturnsMay()
    {
        // Arrange
        string str = "may";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 5);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns May with
    /// <c>"May"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithProperMayInputReturnsMay()
    {
        // Arrange
        string str = "May";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 5);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns June with
    /// <c>"jun"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJunInputReturnsJune()
    {
        // Arrange
        string str = "jun";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 6);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns June with
    /// <c>"June"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJuneInputReturnsJune()
    {
        // Arrange
        string str = "June";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 6);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns July with
    /// <c>"jul"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJulInputReturnsJuly()
    {
        // Arrange
        string str = "jul";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 7);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns July with
    /// <c>"July"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithJulyInputReturnsJuly()
    {
        // Arrange
        string str = "July";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 7);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns August with
    /// <c>"aug"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithAugInputReturnsAugust()
    {
        // Arrange
        string str = "aug";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 8);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns August with
    /// <c>"August"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithAugustInputReturnsAugust()
    {
        // Arrange
        string str = "August";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 8);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns September with
    /// <c>"sep"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSepInputReturnsSeptember()
    {
        // Arrange
        string str = "sep";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 9);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns September with
    /// <c>"September"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithSeptemberInputReturnsSeptember()
    {
        // Arrange
        string str = "September";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 9);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October with
    /// <c>"oct"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithOctInputReturnsOctober()
    {
        // Arrange
        string str = "oct";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October with
    /// <c>"October"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithOctoberInputReturnsOctober()
    {
        // Arrange
        string str = "October";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November with
    /// <c>"nov"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNovInputReturnsNovember()
    {
        // Arrange
        string str = "nov";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November with
    /// <c>"November"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNovemberInputReturnsNovember()
    {
        // Arrange
        string str = "November";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns December with
    /// <c>"dec"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithDecInputReturnsDecember()
    {
        // Arrange
        string str = "dec";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 12);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns December with
    /// <c>"December"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithDecemberInputReturnsDecember()
    {
        // Arrange
        string str = "December";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 12);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day and Month (Long Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"feb14"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14InputReturnsFebruary14()
    {
        // Arrange
        string str = "feb14";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"feb14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14ThInputReturnsFebruary14()
    {
        // Arrange
        string str = "feb14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"feb 14"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14InputReturnsFebruary14()
    {
        // Arrange
        string str = "feb 14";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"feb 14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14ThInputReturnsFebruary14()
    {
        // Arrange
        string str = "feb 14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"February14"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14InputReturnsFebruary14()
    {
        // Arrange
        string str = "February14";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"February14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14ThInputReturnsFebruary14()
    {
        // Arrange
        string str = "February14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"February 14"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14InputReturnsFebruary14()
    {
        // Arrange
        string str = "February 14";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"February 14th"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14ThInputReturnsFebruary14()
    {
        // Arrange
        string str = "February 14th";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14feb"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14FebInputReturnsFebruary14()
    {
        // Arrange
        string str = "14feb";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14thfeb"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThFebInputReturnsFebruary14()
    {
        // Arrange
        string str = "14thfeb";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14 feb"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14SpaceFebInputReturnsFebruary14()
    {
        // Arrange
        string str = "14 feb";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14th feb"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceFebInputReturnsFebruary14()
    {
        // Arrange
        string str = "14th feb";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14February"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14FebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14February";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14thFebruary"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThFebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14thFebruary";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14thofFebruary"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThOfFebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14thofFebruary";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14 February"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14SpaceFebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14 February";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14th February"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceFebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14th February";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14 with
    /// <c>"14th of February"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceOfSpaceFebruaryInputReturnsFebruary14()
    {
        // Arrange
        string str = "14th of February";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Month and Year (Long Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 2015 with
    /// <c>"feb2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb2015InputReturnsFebruary2015()
    {
        // Arrange
        string str = "feb2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 2015 with
    /// <c>"feb 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace2015InputReturnsFebruary2015()
    {
        // Arrange
        string str = "feb 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 2015 with
    /// <c>"February2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary2015InputReturnsFebruary2015()
    {
        // Arrange
        string str = "February2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 2015 with
    /// <c>"February 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace2015InputReturnsFebruary2015()
    {
        // Arrange
        string str = "February 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day, Month, and Year (Long Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb14 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14Space2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb14 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb14th 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14ThSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb14th 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb 14 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14Space2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb 14 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb 14th 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14ThSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb 14th 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14CommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb14th, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFeb14ThCommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb14th, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14CommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"feb 14th, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebSpace14ThCommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "feb 14th, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February14 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14Space2015InputReturns14February2015()
    {
        // Arrange
        string str = "February14 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February14th 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14ThSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February14th 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February 14 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14Space2015InputReturns14February2015()
    {
        // Arrange
        string str = "February 14 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February 14th 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14ThSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February 14th 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14CommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February14th, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14ThCommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February14th, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14CommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"February 14th, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruarySpace14ThCommaSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "February 14th, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14feb2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14Feb2015InputReturns14February2015()
    {
        // Arrange
        string str = "14feb2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14thfeb2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThFeb2015InputReturns14February2015()
    {
        // Arrange
        string str = "14thfeb2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14thoffeb2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThOfFeb2015InputReturns14February2015()
    {
        // Arrange
        string str = "14thoffeb2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14 feb 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14SpaceFebSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14 feb 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14th feb 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceFebSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14th feb 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14th of feb 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceOfSpaceFebSpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14th of feb 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14February2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14February2015InputReturns14February2015()
    {
        // Arrange
        string str = "14February2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14thFebruary2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThFebruary2015InputReturns14February2015()
    {
        // Arrange
        string str = "14thFebruary2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14thofFebruary2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThOfFebruary2015InputReturns14February2015()
    {
        // Arrange
        string str = "14thofFebruary2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14 February 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14SpaceFebruarySpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14 February 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14th February 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceFebruarySpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14th February 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 with
    /// <c>"14th of February 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith14ThSpaceOfSpaceFebruarySpace2015InputReturns14February2015()
    {
        // Arrange
        string str = "14th of February 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day and Month (Short Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10 with
    /// <c>"11/10"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash10InputAndEnUsCultureReturnsNovember10()
    {
        // Arrange
        string str = "11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10 with
    /// <c>"11-10"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash10InputAndEnUsCultureReturnsNovember10()
    {
        // Arrange
        string str = "11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11 with
    /// <c>"11/10"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash10InputAndEnAuCultureReturnsOctober11()
    {
        // Arrange
        string str = "11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11 with
    /// <c>"11-10"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash10InputAndEnAuCultureReturnsOctober11()
    {
        // Arrange
        string str = "11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10 with
    /// <c>"11/10"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash10InputAndJaJpCultureReturnsNovember10()
    {
        // Arrange
        string str = "11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10 with
    /// <c>"11-10"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash10InputAndJaJpCultureReturnsNovember10()
    {
        // Arrange
        string str = "11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Month and Year (Short Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11/2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash2012InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11-2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash2012InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11.2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dot2012InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11/2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash2012InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11-2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash2012InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11.2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dot2012InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11/2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Slash2012InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11-2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dash2012InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"11.2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith11Dot2012InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012/11"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012/11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012-11"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012-11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012.11"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11InputAndEnUsCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012.11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012/11"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012/11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012-11"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012-11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012.11"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11InputAndEnAuCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012.11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012/11"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012/11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012-11"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012-11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 2012 with
    /// <c>"2012.11"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11InputAndJaJpCultureReturnsNovember2012()
    {
        // Arrange
        string str = "2012.11";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Day, Month, and Year (Short Form)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10/11/12"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash12InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10/11/12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10-11-12"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash12InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10-11-12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10.11.12"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot12InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10.11.12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10/11/12"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash12InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10/11/12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10-11-12"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash12InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10-11-12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10.11.12"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot12InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10.11.12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 12, 2010 with
    /// <c>"10/11/12"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash12InputAndJaJpCultureReturns12November2010()
    {
        // Arrange
        string str = "10/11/12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2010, expectedMonth: 11, expectedDay: 12);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 12, 2010 with
    /// <c>"10-11-12"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash12InputAndJaJpCultureReturns12November2010()
    {
        // Arrange
        string str = "10-11-12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2010, expectedMonth: 11, expectedDay: 12);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 12, 2010 with
    /// <c>"10.11.12"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot12InputAndJaJpCultureReturns12November2010()
    {
        // Arrange
        string str = "10.11.12";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2010, expectedMonth: 11, expectedDay: 12);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10/11/2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash2012InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10/11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10-11-2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash2012InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10-11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns October 11, 2012 with
    /// <c>"10.11.2012"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot2012InputAndEnUsCultureReturns11October2012()
    {
        // Arrange
        string str = "10.11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 10, expectedDay: 11);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10/11/2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash2012InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10/11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10-11-2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash2012InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10-11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10.11.2012"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot2012InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "10.11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10/11/2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Slash11Slash2012InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "10/11/2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10-11-2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dash11Dash2012InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "10-11-2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"10.11.2012"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith10Dot11Dot2012InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "10.11.2012";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012/11/10"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11Slash10InputAndEnUsCultureReturns10November2012()
    {
        // Arrange
        string str = "2012/11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012-11-10"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11Dash10InputAndEnUsCultureReturns10November2012()
    {
        // Arrange
        string str = "2012-11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012.11.10"</c> input and <c>"en-US"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11Dot10InputAndEnUsCultureReturns10November2012()
    {
        // Arrange
        string str = "2012.11.10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012/11/10"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11Slash10InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "2012/11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012-11-10"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11Dash10InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "2012-11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012.11.10"</c> input and <c>"en-AU"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11Dot10InputAndEnAuCultureReturns10November2012()
    {
        // Arrange
        string str = "2012.11.10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-AU");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012/11/10"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Slash11Slash10InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "2012/11/10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012-11-10"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dash11Dash10InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "2012-11-10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns November 10, 2012 with
    /// <c>"2012.11.10"</c> input and <c>"ja-JP"</c> culture.
    /// </summary>
    [Test]
    public async Task ParseWith2012Dot11Dot10InputAndJaJpCultureReturns10November2012()
    {
        // Arrange
        string str = "2012.11.10";
        IFormatProvider provider = CultureInfo.GetCultureInfo("ja-JP");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2012, expectedMonth: 11, expectedDay: 10);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Relative Date

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today with
    /// <c>"today"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTodayInputReturnsToday()
    {
        // Arrange
        string str = "today";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns tomorrow with
    /// <c>"tomorrow"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTomorrowInputReturnsTomorrow()
    {
        // Arrange
        string str = "tomorrow";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Tomorrow);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Special Date (New Year)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns New Year with
    /// <c>"ny"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNyInputReturnsNewYear()
    {
        // Arrange
        string str = "ny";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.NewYear);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns New Year with
    /// <c>"New Year"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNewYearInputReturnsNewYear()
    {
        // Arrange
        string str = "New Year";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.NewYear);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Special Date (Christmas Day)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"xmas"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithXmasInputReturnsChristmasDay()
    {
        // Arrange
        string str = "xmas";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"x-mas"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithXDashMasInputReturnsChristmasDay()
    {
        // Arrange
        string str = "x-mas";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"xmas day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithXmasDayInputReturnsChristmasDay()
    {
        // Arrange
        string str = "xmas day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"x-mas day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithXDashMasDayInputReturnsChristmasDay()
    {
        // Arrange
        string str = "x-mas day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"Christmas"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasInputReturnsChristmasDay()
    {
        // Arrange
        string str = "Christmas";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day with
    /// <c>"Christmas Day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasDayInputReturnsChristmasDay()
    {
        // Arrange
        string str = "Christmas Day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Special Date (New Year's Eve)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns New Year's Eve with
    /// <c>"nye"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNyeInputReturnsNewYearsEve()
    {
        // Arrange
        string str = "nye";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.NewYearsEve);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns New Year's Eve with
    /// <c>"New Years Eve"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNewYearsEveInputReturnsNewYearsEve()
    {
        // Arrange
        string str = "New Years Eve";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.NewYearsEve);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns New Year's Eve with
    /// <c>"New Year's Eve"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNewYearApostropheSEveInputReturnsNewYearsEve()
    {
        // Arrange
        string str = "New Year's Eve";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.NewYearsEve);
        await AssertIsEmpty(await GetTimeToken(actual));
    }

    #endregion

    #region Parse Date and Time

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// 2:30:15 p.m. with <c>"Friday 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFriday2Colon30Colon15PmInputReturnsNextFridayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "Friday 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// 2:30:15 p.m. with <c>"Friday at 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayAt2Colon30Colon15PmInputReturnsNextFridayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "Friday at 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmFridayInputReturnsNextFridayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. on Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmOnFridayInputReturnsNextFridayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. on Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// noon with <c>"Friday noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridaySpaceNoonInputReturnsNextFridayAtNoon()
    {
        // Arrange
        string str = "Friday noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// noon with <c>"Friday at noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFridayAtNoonInputReturnsNextFridayAtNoon()
    {
        // Arrange
        string str = "Friday at noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// noon with <c>"noon Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonFridayInputReturnsNextFridayAtNoon()
    {
        // Arrange
        string str = "noon Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns next Friday at
    /// noon with <c>"noon on Friday"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonOnFridayInputReturnsNextFridayAtNoon()
    {
        // Arrange
        string str = "noon on Friday";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedDayOfWeek: DayOfWeek.Friday, expectedDayOfWeekRelation: DayOfWeekRelation.Next);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// 2:30:15 p.m. with <c>"February 14, 2015 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14Comma2015Space2Colon30Colon15PmInputReturns14February2015At2Colon30Colon15Pm()
    {
        // Arrange
        string str = "February 14, 2015 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// 2:30:15 p.m. with <c>"February 14, 2015 at 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14Comma2015At2Colon30Colon15PmInputReturns14February2015At2Colon30Colon15Pm()
    {
        // Arrange
        string str = "February 14, 2015 at 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. February 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmFebruary14Comma2015InputReturns14February2015At2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. February 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. on February 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmOnFebruary14Comma2015InputReturns14February2015At2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. on February 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// noon with <c>"February 14, 2015 noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14Comma2015SpaceNoonInputReturns14February2015AtNoon()
    {
        // Arrange
        string str = "February 14, 2015 noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// noon with <c>"February 14, 2015 at noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithFebruary14Comma2015AtNoonInputReturns14February2015AtNoon()
    {
        // Arrange
        string str = "February 14, 2015 at noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// noon with <c>"noon February 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonFebruary14Comma2015InputReturns14February2015AtNoon()
    {
        // Arrange
        string str = "noon February 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns February 14, 2015 at
    /// noon with <c>"noon on February 14, 2015"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonOnFebruary14Comma2015InputReturns14February2015AtNoon()
    {
        // Arrange
        string str = "noon on February 14, 2015";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedYear: 2015, expectedMonth: 2, expectedDay: 14);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// 2:30:15 p.m. with <c>"today 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithToday2Colon30Colon15PmInputReturnsTodayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "today 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// 2:30:15 p.m. with <c>"today at 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTodayAt2Colon30Colon15PmInputReturnsTodayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "today at 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. today"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmTodayInputReturnsTodayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. today";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. on today"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmOnTodayInputReturnsTodayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. on today";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// noon with <c>"today noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTodaySpaceNoonInputReturnsTodayAtNoon()
    {
        // Arrange
        string str = "today noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// noon with <c>"today at noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithTodayAtNoonInputReturnsTodayAtNoon()
    {
        // Arrange
        string str = "today at noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// noon with <c>"noon today"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonTodayInputReturnsTodayAtNoon()
    {
        // Arrange
        string str = "noon today";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns today at
    /// noon with <c>"noon on today"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonOnTodayInputReturnsTodayAtNoon()
    {
        // Arrange
        string str = "noon on today";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedRelativeDate: RelativeDate.Today);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// 2:30:15 p.m. with <c>"Christmas Day 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasDay2Colon30Colon15PmInputReturnsChristmasDayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "Christmas Day 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// 2:30:15 p.m. with <c>"Christmas Day at 2:30:15 p.m."</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasDayAt2Colon30Colon15PmInputReturnsChristmasDayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "Christmas Day at 2:30:15 p.m.";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. Christmas Day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmChristmasDayInputReturnsChristmasDayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. Christmas Day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// 2:30:15 p.m. with <c>"2:30:15 p.m. on Christmas Day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWith2Colon30Colon15PmOnChristmasDayInputReturnsChristmasDayAt2Colon30Colon15Pm()
    {
        // Arrange
        string str = "2:30:15 p.m. on Christmas Day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedHourPeriod: HourPeriod.Pm, expectedHour: 2, expectedMinute: 30, expectedSecond: 15);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// noon with <c>"Christmas Day noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasDaySpaceNoonInputReturnsChristmasDayAtNoon()
    {
        // Arrange
        string str = "Christmas Day noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// noon with <c>"Christmas Day at noon"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithChristmasDayAtNoonInputReturnsChristmasDayAtNoon()
    {
        // Arrange
        string str = "Christmas Day at noon";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// noon with <c>"noon Christmas Day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonChristmasDayInputReturnsChristmasDayAtNoon()
    {
        // Arrange
        string str = "noon Christmas Day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> returns Christmas Day at
    /// noon with <c>"noon on Christmas Day"</c> input.
    /// </summary>
    [Test]
    public async Task ParseWithNoonOnChristmasDayInputReturnsChristmasDayAtNoon()
    {
        // Arrange
        string str = "noon on Christmas Day";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), expectedSpecialDate: SpecialDate.ChristmasDay);
        await AssertAreEqual(await GetTimeToken(actual), expectedSpecialTime: SpecialTime.Midday);
    }

    #endregion

    #region Parse ISO 8601 Date and Time

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> parses ISO 8601 date and time
    /// input without a time zone as local time, ignoring fractional seconds.
    /// </summary>
    /// <param name="str">The input.</param>
    [Test]
    [Arguments("2026-12-02T14:39:47")]
    [Arguments("2026-12-02t14:39:47")]
    [Arguments("2026-12-02T14:39:47.123")]
    [Arguments("2026-12-02T14:39:47,1234567")]
    public async Task ParseWithIso8601InputReturnsLocalDateTime(string str)
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), 2026, 12, 2);
        await AssertAreEqual(await GetTimeToken(actual), HourPeriod.Pm, 2, 39, 47);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> parses ISO 8601 date and time
    /// input without seconds.
    /// </summary>
    [Test]
    public async Task ParseWithIso8601WithoutSecondsInputReturnsLocalDateTime()
    {
        // Arrange
        string str = "2026-12-02T00:39";
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await AssertAreEqual(await GetDateToken(actual), 2026, 12, 2);
        await AssertAreEqual(await GetTimeToken(actual), HourPeriod.Am, 12, 39);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> converts ISO 8601 date and time
    /// input with a time zone to local time, ignoring fractional seconds.
    /// </summary>
    /// <param name="str">The input.</param>
    /// <param name="utcHour">The expected UTC hour.</param>
    /// <param name="utcMinute">The expected UTC minute.</param>
    [Test]
    [Arguments("2026-12-02T14:39:47Z", 14, 39)]
    [Arguments("2026-12-02T14:39:47z", 14, 39)]
    [Arguments("2026-12-02T14:39:47.123Z", 14, 39)]
    [Arguments("2026-12-02T14:39:47+00:00", 14, 39)]
    [Arguments("2026-12-02T14:39:47+02:00", 12, 39)]
    [Arguments("2026-12-02T14:39:47.123-05:30", 20, 9)]
    [Arguments("2026-12-02T14:39:47+0200", 12, 39)]
    [Arguments("2026-12-02T14:39:47-02", 16, 39)]
    public async Task ParseWithIso8601WithTimeZoneInputReturnsLocalDateTime(string str, int utcHour, int utcMinute)
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");
        DateTime expected = new DateTime(2026, 12, 2, utcHour, utcMinute, 47, DateTimeKind.Utc).ToLocalTime();

        // Act
        TimerStartToken actual = DateTimeToken.Parser.Instance.Parse(str, provider);

        // Assert
        await Assert.That(actual.GetEndTime(new(2026, 1, 1))).IsEqualTo(expected);
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser.Parse(string,IFormatProvider)"/> throws a <see
    /// cref="FormatException"/> for invalid ISO 8601 date and time input.
    /// </summary>
    /// <param name="str">The input.</param>
    [Test]
    [Arguments("2026-02-30T14:39:47")]
    [Arguments("2026-12-02T24:39:47")]
    [Arguments("2026-12-02T14:60:47")]
    [Arguments("2026-12-02T14:39:47ZZ")]
    [Arguments("2026-12-02T14:39.5")]
    [Arguments("2026-12-02T14:39:47+25:00")]
    [Arguments("2026-12-02T14:39:47+02:60")]
    [Arguments("2026-12-02T14:39:47+14:01")]
    public async Task ParseWithInvalidIso8601InputThrowsFormatException(string str)
    {
        // Arrange
        IFormatProvider provider = CultureInfo.GetCultureInfo("en-US");

        // Act & Assert
        await Assert.That(() => DateTimeToken.Parser.Instance.Parse(str, provider)).ThrowsExactly<FormatException>();
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.FromString(string)"/> treats an ISO 8601 time zone offset as part of
    /// the date and time rather than as a timer offset.
    /// </summary>
    [Test]
    public async Task FromStringWithIso8601WithTimeZoneInputReturnsDateTimeToken()
    {
        // Arrange
        DateTime expected = new DateTime(2026, 12, 2, 12, 39, 47, DateTimeKind.Utc).ToLocalTime();

        // Act
        TimerStartToken? actual = TimerStartToken.FromString("2026-12-02T14:39:47.123+02:00");

        // Assert
        await Assert.That(actual).IsTypeOf<DateTimeToken>();
        await Assert.That(actual!.GetEndTime(new(2026, 1, 1))).IsEqualTo(expected);
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.FromString(string)"/> supports a timer offset after an ISO 8601 date
    /// and time.
    /// </summary>
    [Test]
    public async Task FromStringWithIso8601AndOffsetInputReturnsOffsetTimerStartToken()
    {
        // Arrange
        DateTime expected = new DateTime(2026, 12, 2, 14, 39, 47, DateTimeKind.Utc).ToLocalTime().AddMinutes(-5);

        // Act
        TimerStartToken? actual = TimerStartToken.FromString("2026-12-02T14:39:47Z-5m");

        // Assert
        await Assert.That(actual).IsTypeOf<OffsetTimerStartToken>();
        await Assert.That(actual!.GetEndTime(new(2026, 1, 1))).IsEqualTo(expected);
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.FromString(string)"/> treats a suffix that is not a valid time zone
    /// offset as a timer offset.
    /// </summary>
    [Test]
    public async Task FromStringWithIso8601AndInvalidTimeZoneInputReturnsOffsetTimerStartToken()
    {
        // Act
        TimerStartToken? actual = TimerStartToken.FromString("2026-12-02T14:39:47+25:00");

        // Assert
        await Assert.That(actual).IsTypeOf<OffsetTimerStartToken>();
        await Assert.That(actual!.GetEndTime(new(2026, 1, 1))).IsEqualTo(new DateTime(2026, 12, 2, 15, 4, 47));
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.FromString(string)"/> does not treat a valid ISO 8601 time zone offset
    /// as a timer offset when the date and time is out of range.
    /// </summary>
    [Test]
    public async Task FromStringWithOutOfRangeIso8601WithTimeZoneInputReturnsNull()
    {
        // Act
        TimerStartToken? actual = TimerStartToken.FromString("9999-12-31T23:59:59-01:00");

        // Assert
        await Assert.That(actual).IsNull();
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.Parser"/> rejects an ISO 8601 date and time with a time zone whose local
    /// date and time is out of range.
    /// </summary>
    [Test]
    public async Task ParseWithIso8601WithTimeZoneOutOfLocalRangeInputThrowsFormatException()
    {
        // Arrange
        string str;
        if (TimeZoneInfo.Local.GetUtcOffset(new DateTime(9999, 12, 31, 0, 0, 0, DateTimeKind.Utc)) > TimeSpan.Zero)
        {
            str = "9999-12-31T23:59:59Z";
        }
        else if (TimeZoneInfo.Local.GetUtcOffset(new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Utc)) < TimeSpan.Zero)
        {
            str = "0001-01-01T00:00:00Z";
        }
        else
        {
            Skip.Test("The local time zone has no offset at the DateTime range boundaries.");
            return;
        }

        // Act & Assert
        await Assert.That(() => DateTimeToken.Parser.Instance.Parse(str, CultureInfo.GetCultureInfo("en-US"))).ThrowsExactly<FormatException>();
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.TryGetEndTime"/> fails rather than clamps when the local date and time of
    /// the <see cref="DateTimeToken.UtcDateTime"/> is out of range, e.g., after restoring the token in another time
    /// zone.
    /// </summary>
    [Test]
    public async Task TryGetEndTimeWithUtcDateTimeOutOfLocalRangeReturnsFalse()
    {
        // Arrange
        DateTime utcDateTime;
        if (TimeZoneInfo.Local.GetUtcOffset(new DateTime(9999, 12, 31, 0, 0, 0, DateTimeKind.Utc)) > TimeSpan.Zero)
        {
            utcDateTime = new(9999, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        }
        else if (TimeZoneInfo.Local.GetUtcOffset(new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Utc)) < TimeSpan.Zero)
        {
            utcDateTime = new(1, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }
        else
        {
            Skip.Test("The local time zone has no offset at the DateTime range boundaries.");
            return;
        }

        DateTimeToken token = new(
            new NormalDateToken { Year = 9999, Month = 12, Day = 31 },
            new NormalTimeToken { Hour = 11, Minute = 59, Second = 59, HourPeriod = HourPeriod.Pm })
        {
            UtcDateTime = utcDateTime
        };

        // Act
        bool actual = token.TryGetEndTime(new(2026, 1, 1), out _);

        // Assert
        await Assert.That(actual).IsFalse();
    }

    /// <summary>
    /// Tests that <see cref="TimerStartToken.FromString(string)"/> does not throw for an ISO 8601 date and time with
    /// non-ASCII digits in the time zone.
    /// </summary>
    [Test]
    public async Task FromStringWithIso8601WithNonAsciiTimeZoneDigitsInputDoesNotThrow()
    {
        // Act
        TimerStartToken? actual = TimerStartToken.FromString("2026-12-02T14:39:47+\u0660\u0662:00");

        // Assert
        await Assert.That(actual is DateTimeToken).IsFalse();
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> uses the <see cref="DateTimeToken.UtcDateTime"/> rather than
    /// the local date and time from when the token was parsed, so that it follows the system time zone changes.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithUtcDateTimeIgnoresStaleLocalDateTime()
    {
        // Arrange
        DateTime utcDateTime = new(2026, 12, 2, 14, 39, 47, DateTimeKind.Utc);
        DateTimeToken token = new(
            new NormalDateToken { Year = 2026, Month = 12, Day = 5 },
            new NormalTimeToken { Hour = 1, Minute = 2, Second = 3, HourPeriod = HourPeriod.Am })
        {
            UtcDateTime = utcDateTime
        };

        // Act
        DateTime actual = token.GetEndTime(new(2026, 1, 1));

        // Assert
        await Assert.That(actual).IsEqualTo(utcDateTime.ToLocalTime());
    }

    /// <summary>
    /// Tests that an ISO 8601 date and time with a time zone survives XML serialization.
    /// </summary>
    [Test]
    public async Task XmlSerializationWithIso8601WithTimeZoneInputRoundTrips()
    {
        // Arrange
        DateTime expected = new DateTime(2026, 12, 2, 12, 39, 47, DateTimeKind.Utc).ToLocalTime();
        TimerStartToken token = TimerStartToken.FromString("2026-12-02T14:39:47+02:00")!;
        XmlSerializer serializer = new(typeof(TimerStartToken));
        StringWriter writer = new();

        // Act
        serializer.Serialize(writer, token);
        TimerStartToken? actual = (TimerStartToken?)serializer.Deserialize(new StringReader(writer.ToString()));

        // Assert
        await Assert.That(actual).IsTypeOf<DateTimeToken>();
        await Assert.That(((DateTimeToken)actual!).UtcDateTime).IsNotNull();
        await Assert.That(actual.GetEndTime(new(2026, 1, 1))).IsEqualTo(expected);
    }

    #endregion

    #region Get End Time (Day of Week)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 5, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for next Monday and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithNextMondayAnd20150101At000000Returns20150105At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Monday, DayOfWeekRelation = DayOfWeekRelation.Next },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 5, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 2, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for next Friday and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithNextFridayAnd20150101At000000Returns20150102At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Friday, DayOfWeekRelation = DayOfWeekRelation.Next },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 2, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 12, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for Monday after next and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithMondayAfterNextAnd20150101At000000Returns20150112At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Monday, DayOfWeekRelation = DayOfWeekRelation.AfterNext },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 12, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 9, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for Friday after next and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFridayAfterNextAnd20150101At000000Returns20150109At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Friday, DayOfWeekRelation = DayOfWeekRelation.AfterNext },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 9, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 5, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for Monday next week and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithMondayNextWeekAnd20150101At000000Returns20150105At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Monday, DayOfWeekRelation = DayOfWeekRelation.NextWeek },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 5, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 9, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for Friday next week and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFridayNextWeekAnd20150101At000000Returns20150109At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new DayOfWeekDateToken { DayOfWeek = DayOfWeek.Friday, DayOfWeekRelation = DayOfWeekRelation.NextWeek },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 9, 0, 0, 0));
    }

    #endregion

    #region Get End Time (Normal Date)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 14, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for 14 and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith14And20150101At000000Returns20150114At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Day = 14 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 14, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns February 1, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for February and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFebruaryAnd20150101At000000Returns20150201At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Month = 2 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 2, 1, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns February 14, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for February 14 and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFebruary14And20150101At000000Returns20150214At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Month = 2, Day = 14 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 2, 14, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 1, 2016 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for 2016 and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith2016And20150101At000000Returns20160101At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Year = 2016 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2016, 1, 1, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns February 1, 2016 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for February, 2016 and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFebruary2016And20150101At000000Returns20160201At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Year = 2016, Month = 2 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2016, 2, 1, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns February 14, 2016 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for February 14, 2016 and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithFebruary142016And20150101At000000Returns20160214At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new NormalDateToken { Year = 2016, Month = 2, Day = 14 },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2016, 2, 14, 0, 0, 0));
    }

    #endregion

    #region Get End Time (Relative Date)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 1, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for today at 12 p.m. and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithTodayAnd20150101At000000Returns20150101At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new RelativeDateToken { RelativeDate = RelativeDate.Today },
            TimeToken = new NormalTimeToken { HourPeriod = HourPeriod.Pm, Hour = 12, Minute = 0, Second = 0 }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 12, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 2, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for tomorrow at 12 p.m. and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithTomorrowAnd20150101At000000Returns20150102At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new RelativeDateToken { RelativeDate = RelativeDate.Tomorrow },
            TimeToken = new NormalTimeToken { HourPeriod = HourPeriod.Pm, Hour = 12, Minute = 0, Second = 0 }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 2, 12, 0, 0));
    }

    #endregion

    #region Get End Time (Special Date)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 1, 2016 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for the New Year and start time of December 31, 2015 at 10:00:00 p.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithNewYearAnd20151231At220000Returns20160101At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 12, 31, 22, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new SpecialDateToken { SpecialDate = SpecialDate.NewYear },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2016, 1, 1, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns December 25, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for Christmas Day and start time of December 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithChristmasDayAnd20151201At000000Returns20151225At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 12, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new SpecialDateToken { SpecialDate = SpecialDate.ChristmasDay },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 12, 25, 0, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns December 31, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for New Year's Eve and start time of December 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithNewYearsEveAnd20151201At000000Returns20151231At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 12, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new SpecialDateToken { SpecialDate = SpecialDate.NewYearsEve },
            TimeToken = new EmptyTimeToken()
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 12, 31, 0, 0, 0));
    }

    #endregion

    #region Get End Time (Normal Time)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 1, 2015 at 3:45:15 p.m. for a <see
    /// cref="DateTimeToken"/> for 3:45:15 p.m. and start time of January 1, 2015 at 12:00:00 p.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith154515And20150101At120000Returns20150101At154515()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 12, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new EmptyDateToken(),
            TimeToken = new NormalTimeToken { HourPeriod = HourPeriod.Pm, Hour = 3, Minute = 45, Second = 15 }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 15, 45, 15));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 2, 2015 at 3:45:15 a.m. for a <see
    /// cref="DateTimeToken"/> for 3:45:15 a.m. and start time of January 1, 2015 at 12:00:00 p.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWith034515And20150101At120000Returns20150102At034515()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 12, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new EmptyDateToken(),
            TimeToken = new NormalTimeToken { HourPeriod = HourPeriod.Am, Hour = 3, Minute = 45, Second = 15 }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 2, 3, 45, 15));
    }

    #endregion

    #region Get End Time (Special Time)

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 1, 2015 at 12:00:00 p.m. for a <see
    /// cref="DateTimeToken"/> for midday and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithMiddayAnd20150101At000000Returns20150101At120000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new EmptyDateToken(),
            TimeToken = new SpecialTimeToken { SpecialTime = SpecialTime.Midday }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 1, 12, 0, 0));
    }

    /// <summary>
    /// Tests that <see cref="DateTimeToken.GetEndTime"/> returns January 2, 2015 at 12:00:00 a.m. for a <see
    /// cref="DateTimeToken"/> for midnight and start time of January 1, 2015 at 12:00:00 a.m.
    /// </summary>
    [Test]
    public async Task GetEndTimeWithMidnightAnd20150101At000000Returns20150102At000000()
    {
        // Arrange
        DateTime startTime = new(2015, 1, 1, 0, 0, 0);
        DateTimeToken dateTimeToken = new()
        {
            DateToken = new EmptyDateToken(),
            TimeToken = new SpecialTimeToken { SpecialTime = SpecialTime.Midnight }
        };

        // Act
        DateTime endTime = dateTimeToken.GetEndTime(startTime);

        // Assert
        await Assert.That(endTime).IsEqualTo(new DateTime(2015, 1, 2, 0, 0, 0));
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Asserts that a <see cref="DateToken"/> is an instance of the <see cref="DayOfWeekDateToken"/> class and
    /// that its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="DateToken"/>.</param>
    /// <param name="expectedDayOfWeek">The expected day of week.</param>
    /// <param name="expectedDayOfWeekRelation">The expected relation between the day of week and date.</param>
    private static async Task AssertAreEqual(DateToken actual, DayOfWeek? expectedDayOfWeek, DayOfWeekRelation? expectedDayOfWeekRelation)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(DayOfWeekDateToken));
        await Assert.That(((DayOfWeekDateToken)actual).DayOfWeek).IsEqualTo(expectedDayOfWeek);
        await Assert.That(((DayOfWeekDateToken)actual).DayOfWeekRelation).IsEqualTo(expectedDayOfWeekRelation);
    }

    /// <summary>
    /// Asserts that a <see cref="DateToken"/> is an instance of the <see cref="NormalDateToken"/> class and that
    /// its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="DateToken"/>.</param>
    /// <param name="expectedYear">The expected year.</param>
    /// <param name="expectedMonth">The expected month.</param>
    /// <param name="expectedDay">The expected day.</param>
    private static async Task AssertAreEqual(DateToken actual, int? expectedYear = null, int? expectedMonth = null, int? expectedDay = null)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(NormalDateToken));
        await Assert.That(((NormalDateToken)actual).Year).IsEqualTo(expectedYear);
        await Assert.That(((NormalDateToken)actual).Month).IsEqualTo(expectedMonth);
        await Assert.That(((NormalDateToken)actual).Day).IsEqualTo(expectedDay);
    }

    /// <summary>
    /// Asserts that a <see cref="DateToken"/> is an instance of the <see cref="RelativeDateToken"/> class and that
    /// its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="DateToken"/>.</param>
    /// <param name="expectedRelativeDate">The expected <see cref="RelativeDate"/>.</param>
    private static async Task AssertAreEqual(DateToken actual, RelativeDate expectedRelativeDate)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(RelativeDateToken));
        await Assert.That(((RelativeDateToken)actual).RelativeDate).IsEqualTo(expectedRelativeDate);
    }

    /// <summary>
    /// Asserts that a <see cref="DateToken"/> is an instance of the <see cref="SpecialDateToken"/> class and that
    /// its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="DateToken"/>.</param>
    /// <param name="expectedSpecialDate">The expected <see cref="SpecialDate"/>.</param>
    private static async Task AssertAreEqual(DateToken actual, SpecialDate expectedSpecialDate)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(SpecialDateToken));
        await Assert.That(((SpecialDateToken)actual).SpecialDate).IsEqualTo(expectedSpecialDate);
    }

    /// <summary>
    /// Asserts that a <see cref="TimeToken"/> is an instance of the <see cref="NormalTimeToken"/> class and that
    /// its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimeToken"/>.</param>
    /// <param name="expectedHourPeriod">The expected <see cref="HourPeriod"/>.</param>
    /// <param name="expectedHour">The expected hour.</param>
    /// <param name="expectedMinute">The expected minute.</param>
    /// <param name="expectedSecond">The expected second.</param>
    private static async Task AssertAreEqual(TimeToken actual, HourPeriod expectedHourPeriod, int expectedHour, int expectedMinute = 0, int expectedSecond = 0)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(NormalTimeToken));
        await Assert.That(((NormalTimeToken)actual).HourPeriod).IsEqualTo(expectedHourPeriod);
        await Assert.That(((NormalTimeToken)actual).Hour).IsEqualTo(expectedHour);
        await Assert.That(((NormalTimeToken)actual).Minute).IsEqualTo(expectedMinute);
        await Assert.That(((NormalTimeToken)actual).Second).IsEqualTo(expectedSecond);
    }

    /// <summary>
    /// Asserts that a <see cref="TimeToken"/> is an instance of the <see cref="SpecialTimeToken"/> class and that
    /// its value is equal to the specified parameters.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimeToken"/>.</param>
    /// <param name="expectedSpecialTime">The expected <see cref="SpecialTime"/>.</param>
    private static async Task AssertAreEqual(TimeToken actual, SpecialTime expectedSpecialTime)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(SpecialTimeToken));
        await Assert.That(((SpecialTimeToken)actual).SpecialTime).IsEqualTo(expectedSpecialTime);
    }

    /// <summary>
    /// Asserts that a <see cref="DateToken"/> is an instance of the <see cref="EmptyDateToken"/> class.
    /// </summary>
    /// <param name="actual">The actual <see cref="DateToken"/>.</param>
    private static async Task AssertIsEmpty(DateToken actual)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(EmptyDateToken));
    }

    /// <summary>
    /// Asserts that a <see cref="TimeToken"/> is an instance of the <see cref="EmptyTimeToken"/> class.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimeToken"/>.</param>
    private static async Task AssertIsEmpty(TimeToken actual)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(EmptyTimeToken));
    }

    /// <summary>
    /// Asserts that a <see cref="TimerStartToken"/> is an instance of the <see cref="DateTimeToken"/> class and
    /// returns the value of its <see cref="DateTimeToken.DateToken"/> property.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimerStartToken"/>.</param>
    /// <returns>The value of the <see cref="DateTimeToken.DateToken"/> property.</returns>
    private static async Task<DateToken> GetDateToken(TimerStartToken actual)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(DateTimeToken));
        return ((DateTimeToken)actual).DateToken!;
    }

    /// <summary>
    /// Asserts that a <see cref="TimerStartToken"/> is an instance of the <see cref="DateTimeToken"/> class and
    /// returns the value of its <see cref="DateTimeToken.TimeToken"/> property.
    /// </summary>
    /// <param name="actual">The actual <see cref="TimerStartToken"/>.</param>
    /// <returns>The value of the <see cref="DateTimeToken.TimeToken"/> property.</returns>
    private static async Task<TimeToken> GetTimeToken(TimerStartToken actual)
    {
        await Assert.That(actual.GetType()).IsEqualTo(typeof(DateTimeToken));
        return ((DateTimeToken)actual).TimeToken!;
    }

    #endregion
}

