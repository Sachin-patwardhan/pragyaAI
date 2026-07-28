namespace PragyaAI.SharedKernel.Common;

/// <summary>
/// Provides guard clause methods for validating arguments.
/// </summary>
public static class Guard
{
    public static void AgainstNull(
        object? value,
        string parameterName)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);
    }

    public static void AgainstNullOrWhiteSpace(
        string? value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                $"{parameterName} cannot be null or whitespace.",
                parameterName);
        }
    }

    public static void AgainstEmptyGuid(
        Guid value,
        string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException(
                $"{parameterName} cannot be an empty GUID.",
                parameterName);
        }
    }

    public static void AgainstNegative(
        decimal value,
        string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Value cannot be negative.");
        }
    }

    public static void AgainstNegativeOrZero(
        int value,
        string parameterName)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Value must be greater than zero.");
        }
    }
}