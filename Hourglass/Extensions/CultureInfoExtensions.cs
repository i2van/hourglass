// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CultureInfoExtensions.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Hourglass.Extensions;

// ReSharper disable ExceptionNotDocumented

/// <summary>
/// Provides extensions methods for the <see cref="CultureInfo"/> class and the related <see
/// cref="IFormatProvider"/> interface.
/// </summary>
public static partial class CultureInfoExtensions
{
    [GeneratedRegex("^.*M.*d.*y.*$")]
    private static partial Regex MonthFirstRegex();

    [GeneratedRegex("^.*y.*M.*d.*$")]
    private static partial Regex YearFirstRegex();

    /// <param name="provider">An <see cref="IFormatProvider"/>.</param>
    extension(IFormatProvider provider)
    {
        /// <summary>
        /// Returns a value indicating whether an <see cref="IFormatProvider"/> prefers the month-day-year ordering in
        /// date representations.
        /// </summary>
        /// <returns>A value indicating whether the specified <see cref="IFormatProvider"/> prefers the month-day-year
        /// ordering in date representations.</returns>
        public bool IsMonthFirst =>
            MonthFirstRegex().IsMatch(provider.GetShortDatePattern());

        /// <summary>
        /// Returns a value indicating whether an <see cref="IFormatProvider"/> prefers the year-month-day ordering in
        /// date representations.
        /// </summary>
        /// <returns>A value indicating whether the specified <see cref="IFormatProvider"/> prefers the year-month-day
        /// ordering in date representations.</returns>
        public bool IsYearFirst =>
            YearFirstRegex().IsMatch(provider.GetShortDatePattern());

        private string GetShortDatePattern() =>
            ((DateTimeFormatInfo?)provider.GetFormat(typeof(DateTimeFormatInfo)))!.ShortDatePattern;
    }
}