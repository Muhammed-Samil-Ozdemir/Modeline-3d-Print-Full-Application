using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class FixedCostUpdateValidator : AbstractValidator<FixedCostUpdateDTO>
{
    public FixedCostUpdateValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required!");
        RuleFor(c => c.Cost)
            .GreaterThan(0)
            .WithMessage("Cost must be greater than zero!");
    }
}
