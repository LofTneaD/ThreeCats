using System.ComponentModel.DataAnnotations;

namespace ThreeCats.Application.DTOs.Doctors;

public sealed record CreateDoctorDto(
    [property: Required(ErrorMessage = "Введите фамилию.")]
    [property: StringLength(100, ErrorMessage = "Фамилия не должна превышать 100 символов.")]
    string LastName,

    [property: Required(ErrorMessage = "Введите имя.")]
    [property: StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов.")]
    string FirstName,

    [property: StringLength(100, ErrorMessage = "Отчество не должно превышать 100 символов.")]
    string? MiddleName,

    [property: Required(ErrorMessage = "Введите номер телефона.")]
    [property: RegularExpression(
        @"^\+7 \(\d{3}\) \d{3}-\d{2}-\d{2}$",
        ErrorMessage = "Введите полный номер телефона в формате +7 (999) 999-99-99.")]
    string PhoneNumber,

    [property: EmailAddress(ErrorMessage = "Введите корректный адрес электронной почты.")]
    [property: StringLength(255, ErrorMessage = "Адрес электронной почты не должен превышать 255 символов.")]
    string? Email,

    [property: Required(ErrorMessage = "Введите пароль.")]
    string Password,

    [property: Required(ErrorMessage = "Введите специализацию.")]
    [property: StringLength(200, ErrorMessage = "Специализация не должна превышать 200 символов.")]
    string Specialization,

    [property: StringLength(2000, ErrorMessage = "Описание не должно превышать 2000 символов.")]
    string Description,

    bool IsActive
);
