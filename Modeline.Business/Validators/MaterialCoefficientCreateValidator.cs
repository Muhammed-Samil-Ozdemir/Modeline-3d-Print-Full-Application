using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class MaterialCoefficientCreateValidator : AbstractValidator<MaterialCoefficientCreateDTO>
{
    public MaterialCoefficientCreateValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required!");

        RuleFor(c => c.Coefficient)
            .GreaterThan(0)
            .WithMessage("Coefficient must be greater than zero!");
    }
}