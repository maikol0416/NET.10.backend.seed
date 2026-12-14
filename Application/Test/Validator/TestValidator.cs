using Application.Dto;
using Domain.BoundedContext.Sample;
using FluentValidation;

namespace Application.Validator;

/// <summary>
/// Validación de entrada (forma del request). Las reglas de negocio viven en el agregado.
/// </summary>
public class TestValidator : AbstractValidator<TestDto>
{
    public TestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode("NameEmpty")
            .WithMessage("El nombre es obligatorio.")
            .MaximumLength(TestAgg.NameMaxLength)
            .WithErrorCode("NameTooLong")
            .WithName(nameof(TestDto.Name));

        RuleFor(x => x.Description)
            .MaximumLength(TestAgg.DescriptionMaxLength)
            .WithErrorCode("DescriptionTooLong")
            .WithName(nameof(TestDto.Description));
    }
}
