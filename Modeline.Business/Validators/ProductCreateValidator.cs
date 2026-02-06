using FluentValidation;
using Modeline.Entity.DTOs;

public sealed class ProductCreateValidator : AbstractValidator<ProductCreateDTO>
{
    public ProductCreateValidator()
    {
        RuleFor(p => p.CustomerName)
            .NotEmpty()
            .WithMessage("CustomerName is required!");

        RuleFor(p => p.Weight)
            .GreaterThan(0)
            .WithMessage("Weight must be greater than zero!");

        RuleFor(p => p.PrintingTime)
            .GreaterThan(0)
            .WithMessage("PrintingTime must be greater than zero!");

        RuleFor(p => p.MaterialCoefficientId)
            .NotEmpty()
            .WithMessage("MaterialCoefficientId is required!");

        RuleFor(p => p.PrintingDate)
            .Must(d => d > DateOnly.MinValue)
            .WithMessage("PrintingDate is required!");
    }
}
