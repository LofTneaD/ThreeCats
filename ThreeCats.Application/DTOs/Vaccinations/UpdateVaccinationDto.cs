using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.Vaccinations;

public sealed record UpdateVaccinationDto(
    Guid Id,
    Guid? VisitId,

    [property: Required(ErrorMessage = "Введите название вакцины.")]
    [property: StringLength(150, ErrorMessage = "Название вакцины не должно превышать 150 символов.")]
    string VaccineName,

    [property: StringLength(100, ErrorMessage = "Номер партии не должен превышать 100 символов.")]
    string BatchNumber,

    DateOnly VaccinatedAt,
    DateOnly? NextDueAt,

    [property: StringLength(2000, ErrorMessage = "Примечание не должно превышать 2000 символов.")]
    string Notes
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Id == Guid.Empty)
            yield return new ValidationResult(
                "Не указан идентификатор вакцинации.", [nameof(Id)]);

        if (VaccinatedAt > DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult(
                "Дата вакцинации не может быть в будущем.",
                [nameof(VaccinatedAt)]);

        if (NextDueAt.HasValue && NextDueAt.Value < VaccinatedAt)
            yield return new ValidationResult(
                "Дата следующей вакцинации не может быть раньше даты текущей.",
                [nameof(NextDueAt)]);
    }
}
