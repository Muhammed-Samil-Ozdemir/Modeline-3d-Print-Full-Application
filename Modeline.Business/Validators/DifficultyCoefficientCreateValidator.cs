using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class DifficultyCoefficientCreateValidator : AbstractValidator<DifficultyCoefficientCreateDTO>
{
    public DifficultyCoefficientCreateValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required!");

        RuleFor(c => c.Coefficient)
            .GreaterThan(0)
            .WithMessage("Coefficient must be greater than zero!");

        RuleFor(c => c.LowerLimit)
            .GreaterThan(0)
            .WithMessage("LowerLimit must be greater than zero!");
    }
}
