using System;

using Hourglass.Extensions;
using Hourglass.Properties;

namespace Hourglass.Parsing;

// ReSharper disable ExceptionNotDocumented

/// <summary>
/// Represents a <see cref="TimerStartToken"/> with a time span offset added to or subtracted from it (e.g.,
/// <c>"5 minutes + 3 minutes"</c>, <c>"until 10:00 - 5 minutes"</c>).
/// </summary>
public sealed class OffsetTimerStartToken : TimerStartToken
{
    /// <summary>
    /// Gets or sets the <see cref="TimerStartToken"/> the offset is applied to.
    /// </summary>
    public TimerStartToken? Input { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the offset is subtracted rather than added.
    /// </summary>
    public bool Negative { get; set; }

    /// <summary>
    /// Gets or sets the time span offset.
    /// </summary>
    public TimeSpanToken? Offset { get; set; }

    /// <inheritdoc />
    protected override bool IsValid => Input?.IsValidToken == true && Offset?.IsValidToken == true;

    /// <inheritdoc />
    public override DateTime GetEndTime(DateTime startTime)
    {
        ThrowIfNotValid();

        // A date and time input may already be past as long as the offset moves the end time to the future, while the
        // result of each step of a chain must not be before the start time
        DateTime inputEndTime = Input is DateTimeToken
            ? Input.GetUncheckedEndTime(startTime)
            : Input!.GetEndTime(startTime);

        DateTime endTime = ApplyOffset(inputEndTime);

        if (endTime < startTime)
        {
            throw new InvalidOperationException("The end time is less than the start time");
        }

        return endTime;
    }

    /// <inheritdoc />
    internal override DateTime GetUncheckedEndTime(DateTime startTime)
    {
        ThrowIfNotValid();

        return ApplyOffset(Input!.GetUncheckedEndTime(startTime));
    }

    /// <summary>
    /// Applies the <see cref="Offset"/> to the end time of the <see cref="Input"/>.
    /// </summary>
    /// <param name="inputEndTime">The end time of the <see cref="Input"/>.</param>
    /// <returns>The end time with the <see cref="Offset"/> applied.</returns>
    /// <exception cref="InvalidOperationException">If the end time could not be computed.</exception>
    private DateTime ApplyOffset(DateTime inputEndTime)
    {
        if (!Negative)
        {
            return Offset!.GetEndTime(inputEndTime);
        }

        if (!Offset!.TryGetStartTime(inputEndTime, out DateTime endTime))
        {
            throw new InvalidOperationException("The end time could not be computed");
        }

        return endTime;
    }

    /// <summary>
    /// Returns the start time for which <see cref="GetEndTime"/> yields the specified end time, if the input is a
    /// <see cref="TimeSpanToken"/> or an <see cref="OffsetTimerStartToken"/> that can be inverted.
    /// </summary>
    /// <param name="endTime">The end time.</param>
    /// <param name="startTime">The start time if it could be computed, or <see cref="DateTime.MinValue"/> otherwise.</param>
    /// <returns><see langword="true"/> if the start time could be computed, or <see langword="false"/> otherwise.</returns>
    public bool TryGetStartTime(DateTime endTime, out DateTime startTime)
    {
        ThrowIfNotValid();

        startTime = DateTime.MinValue;

        try
        {
            DateTime inputEndTime;

            if (Negative)
            {
                inputEndTime = Offset!.GetEndTime(endTime);
            }
            else if (!Offset!.TryGetStartTime(endTime, out inputEndTime))
            {
                return false;
            }

            if (Input is TimeSpanToken inputTimeSpan)
            {
                return inputTimeSpan.TryGetStartTime(inputEndTime, out startTime);
            }

            if (Input is OffsetTimerStartToken inputOffset)
            {
                return inputOffset.TryGetStartTime(inputEndTime, out startTime);
            }

            return false;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            startTime = DateTime.MinValue;
            return false;
        }
    }


    /// <inheritdoc />
    protected override string ToString(IFormatProvider provider)
    {
        try
        {
            ThrowIfNotValid();

            string formatString = Negative
                ? Resources.ResourceManager.GetString(nameof(Resources.OffsetTimerStartTokenNegativeFormatString), provider)
                : Resources.ResourceManager.GetString(nameof(Resources.OffsetTimerStartTokenPositiveFormatString), provider);

            return string.Format(
                Resources.ResourceManager.GetEffectiveProvider(provider),
                formatString,
                Input!.ToString(),
                Offset!.ToString());
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return GetType().ToString();
        }
    }
}
