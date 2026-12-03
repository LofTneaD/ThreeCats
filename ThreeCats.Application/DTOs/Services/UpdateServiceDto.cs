using System.ComponentModel.DataAnnotations;
using ThreeCats.Application.Validation;

namespace ThreeCats.Application.DTOs.Services;

public sealed record UpdateServiceDto(
    Guid Id,

    [property: Required(ErrorMessage = "Введите название услуги.")]
    [property: StringLength(150, ErrorMessage = "Название услуги не должно превышать 150 символов.")]
    string Name,

    [property: StringLength(2000, ErrorMessage = "Описание услуги не должно превышать 2000 символов.")]
    string Description,

    [property: Range(typeof(decimal), "0.01", "99999999.99",
        ErrorMessage = "Стоимость услуги должна быть от 0,01 до 99 999 999,99 руб.",
        ParseLimitsInInvariantCulture = true)]
    [property: DecimalPlaces(2, ErrorMessage = "Стоимость услуги не должна содержать больше двух знаков после запятой.")]
    decimal Price,

    bool IsActive
);
