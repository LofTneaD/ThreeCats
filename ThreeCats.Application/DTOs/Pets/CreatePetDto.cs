using System.ComponentModel.DataAnnotations;
using ThreeCats.Application.Validation;
using ThreeCats.Domain.Enums;

namespace ThreeCats.Application.DTOs.Pets;

public sealed record CreatePetDto(
    Guid ClientId,

    [property: Required(ErrorMessage = "Введите кличку питомца.")]
    [property: NotWhiteSpace(ErrorMessage = "Введите кличку питомца.")]
    [property: StringLength(100, ErrorMessage = "Кличка не должна превышать 100 символов.")]
    string Name,

    [property: Required(ErrorMessage = "Укажите вид животного.")]
    [property: NotWhiteSpace(ErrorMessage = "Укажите вид животного.")]
    [property: StringLength(50, ErrorMessage = "Вид животного не должен превышать 50 символов.")]
    string Species,

    [property: Required(ErrorMessage = "Укажите породу.")]
    [property: NotWhiteSpace(ErrorMessage = "Укажите породу.")]
    [property: StringLength(100, ErrorMessage = "Порода не должна превышать 100 символов.")]
    string Breed,

    PetSex Sex,
    DateOnly BirthDate,

    [property: Range(typeof(decimal), "0.01", "999.99",
        ErrorMessage = "Вес должен быть от 0,01 до 999,99 кг.")]
    [property: DecimalPlaces(2,
        ErrorMessage = "Вес не должен содержать больше двух знаков после запятой.")]
    decimal? Weight,

    [property: StringLength(2000, ErrorMessage = "Заметки не должны превышать 2000 символов.")]
    string? Notes
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ClientId == Guid.Empty)
        {
            yield return new ValidationResult(
                "Выберите владельца питомца.",
                [nameof(ClientId)]);
        }

        if (BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Дата рождения не может быть в будущем.",
                [nameof(BirthDate)]);
        }

        if (!Enum.IsDefined(Sex))
        {
            yield return new ValidationResult(
                "Укажите корректный пол питомца.",
                [nameof(Sex)]);
        }
    }
}
