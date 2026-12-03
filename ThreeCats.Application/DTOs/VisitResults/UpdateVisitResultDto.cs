using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.VisitResults;

public sealed record UpdateVisitResultDto(
    Guid Id,

    [property: Required(ErrorMessage = "Введите название исследования.")]
    [property: StringLength(150, ErrorMessage = "Название исследования не должно превышать 150 символов.")]
    string Name,

    [property: Required(ErrorMessage = "Введите результат исследования.")]
    [property: StringLength(4000, ErrorMessage = "Результат исследования не должен превышать 4000 символов.")]
    string Result,

    [property: StringLength(150, ErrorMessage = "Референсный диапазон не должен превышать 150 символов.")]
    string? ReferenceRange,

    DateTime PerformedAt,

    [property: StringLength(2048, ErrorMessage = "Ссылка на файл не должна превышать 2048 символов.")]
    string? FileUrl
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Id == Guid.Empty)
            yield return new ValidationResult(
                "Не указан идентификатор результата исследования.",
                [nameof(Id)]);

        if (PerformedAt > DateTime.Now)
            yield return new ValidationResult(
                "Дата проведения исследования не может быть в будущем.",
                [nameof(PerformedAt)]);
    }
}
