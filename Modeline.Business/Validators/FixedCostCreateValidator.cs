using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class FixedCostCreateValidator : AbstractValidator<FixedCostCreateDTO>
{
    public FixedCostCreateValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required!");

        RuleFor(c => c.Cost)
            .GreaterThan(0)
            .WithMessage("Cost must be greater than zero!");
    }
}
