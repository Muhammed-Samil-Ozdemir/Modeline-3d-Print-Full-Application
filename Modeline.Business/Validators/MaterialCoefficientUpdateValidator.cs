using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class MaterialCoefficientUpdateValidator : AbstractValidator<MaterialCoefficientUpdateDTO>
{
    public MaterialCoefficientUpdateValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required!");
    }
}
