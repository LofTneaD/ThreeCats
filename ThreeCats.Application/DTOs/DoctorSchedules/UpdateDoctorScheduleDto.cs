using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.DoctorSchedules;

public sealed record UpdateDoctorScheduleDto(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool IsActive
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Id == Guid.Empty)
            yield return new ValidationResult(
                "Не указан идентификатор расписания.", [nameof(Id)]);

        if (!Enum.IsDefined(DayOfWeek))
            yield return new ValidationResult(
                "Укажите корректный день недели.", [nameof(DayOfWeek)]);

        if (EndTime <= StartTime)
            yield return new ValidationResult(
                "Время окончания должно быть позже времени начала.",
                [nameof(EndTime)]);
    }
}
