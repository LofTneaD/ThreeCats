using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.Visits;

public sealed record CreateVisitDto(
    Guid AppointmentId,
    Guid DoctorId,

    [property: StringLength(2000, ErrorMessage = "Жалобы не должны превышать 2000 символов.")]
    string Complaints,

    [property: StringLength(2000, ErrorMessage = "Диагноз не должен превышать 2000 символов.")]
    string Diagnosis,

    [property: StringLength(2000, ErrorMessage = "Лечение не должно превышать 2000 символов.")]
    string Treatment,

    [property: StringLength(2000, ErrorMessage = "Рекомендации не должны превышать 2000 символов.")]
    string Recommendations,

    [property: StringLength(2000, ErrorMessage = "Примечание не должно превышать 2000 символов.")]
    string Notes
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (AppointmentId == Guid.Empty)
            yield return new ValidationResult(
                "Не указана запись на приём.", [nameof(AppointmentId)]);

        if (DoctorId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите ветеринарного врача.", [nameof(DoctorId)]);
    }
}
