using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.Validation;

public static class DataAnnotationsValidator
{
    public static void Validate<T>(T instance)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(instance);

        var context = new ValidationContext(instance);

        Validator.ValidateObject(
            instance,
            context,
            validateAllProperties: true);
    }
}
