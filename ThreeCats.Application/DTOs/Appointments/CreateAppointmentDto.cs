using System.ComponentModel.DataAnnotations;
using ThreeCats.Domain.Enums;

namespace ThreeCats.Application.DTOs.Appointments;

public sealed record CreateAppointmentDto(
    Guid ClientId,
    Guid PetId,
    Guid DoctorId,
    Guid ServiceId,
    Guid CreatedByUserId,
    DateTime StartAt,
    DateTime EndAt,
    AppointmentStatus Status,

    [property: StringLength(2000,
        ErrorMessage = "Комментарий не должен превышать 2000 символов.")]
    string Comment
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ClientId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите клиента.", [nameof(ClientId)]);

        if (PetId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите питомца.", [nameof(PetId)]);

        if (DoctorId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите ветеринарного врача.", [nameof(DoctorId)]);

        if (ServiceId == Guid.Empty)
            yield return new ValidationResult(
                "Выберите услугу.", [nameof(ServiceId)]);

        if (CreatedByUserId == Guid.Empty)
            yield return new ValidationResult(
                "Не удалось определить пользователя, создавшего запись.",
                [nameof(CreatedByUserId)]);

        if (EndAt <= StartAt)
            yield return new ValidationResult(
                "Время окончания должно быть позже времени начала.",
                [nameof(EndAt)]);

        if (Status == AppointmentStatus.Scheduled &&
            StartAt <= DateTime.Now)
        {
            yield return new ValidationResult(
                "Для запланированной записи укажите будущую дату и время приёма.",
                [nameof(StartAt)]);
        }

        if (!Enum.IsDefined(Status))
            yield return new ValidationResult(
                "Укажите корректный статус записи.",
                [nameof(Status)]);
    }
}
