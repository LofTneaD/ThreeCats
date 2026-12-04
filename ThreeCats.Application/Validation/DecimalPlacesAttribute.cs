using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DecimalPlacesAttribute : ValidationAttribute
{
    private readonly int _decimalPlaces;

    public DecimalPlacesAttribute(int decimalPlaces)
    {
        if (decimalPlaces < 0)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

        _decimalPlaces = decimalPlaces;
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        if (value is not decimal number)
            return false;

        return decimal.Round(number, _decimalPlaces) == number;
    }
}
