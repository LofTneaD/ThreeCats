using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.DoctorSchedules;

public sealed record CreateDoctorScheduleDto(
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool IsActive
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (DoctorId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите врача.", [nameof(DoctorId)]);

        if (!Enum.IsDefined(DayOfWeek))
            yield return new ValidationResult(
                "Укажите корректный день недели.", [nameof(DayOfWeek)]);

        if (EndTime <= StartTime)
            yield return new ValidationResult(
                "Время окончания должно быть позже времени начала.",
                [nameof(EndTime)]);
    }
}
