using System.ComponentModel.DataAnnotations;
using ThreeCats.Application.DTOs.Services;
using ThreeCats.Application.Validation;

namespace ThreeCats.Tests.Validation;

public class ServiceValidatorTests
{
    [Fact]
    public void Validate_EmptyName_ThrowsValidationException()
    {
        // Arrange
        var dto = new CreateServiceDto(
            Name: "",
            Description: "Описание услуги",
            Price: 1000m,
            IsActive: true);

        // Act
        var exception = Assert.Throws<ValidationException>(
            () => ServiceValidator.Validate(dto));

        // Assert
        Assert.Equal("Введите название услуги.", exception.Message);
    }
}
