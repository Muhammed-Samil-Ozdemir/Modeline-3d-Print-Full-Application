using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class CalculateCostRequestValidator : AbstractValidator<CalculateCostRequestDTO>
{
    public CalculateCostRequestValidator()
    {
        RuleFor(c => c.Weight)
            .GreaterThan(0)
            .WithMessage("Weight must be greater than zero!");

        RuleFor(c => c.PrintingTime)
            .GreaterThan(0)
            .WithMessage("PrintingTime must be greater than zero!");
    }
}
