namespace System;

/// <summary>
/// Extension methods for <see cref="IComparable{T}"/>.
/// </summary>
public static class AbpComparableExtensions
{
    /// <summary>
    /// Checks a value is between a minimum and maximum value.
    /// </summary>
    /// <param name="value">The value to be checked</param>
    /// <param name="minInclusiveValue">Minimum (inclusive) value</param>
    /// <param name="maxInclusiveValue">Maximum (inclusive) value</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="minInclusiveValue"/> is greater than <paramref name="maxInclusiveValue"/>.
    /// </exception>
    public static bool IsBetween<T>(this T value, T minInclusiveValue, T maxInclusiveValue) where T : IComparable<T>
    {
        if (minInclusiveValue.CompareTo(maxInclusiveValue) > 0)
        {
            throw new ArgumentException(
                $"{nameof(minInclusiveValue)} can not be greater than {nameof(maxInclusiveValue)}!",
                nameof(minInclusiveValue));
        }

        return value.CompareTo(minInclusiveValue) >= 0 && value.CompareTo(maxInclusiveValue) <= 0;
    }
}
