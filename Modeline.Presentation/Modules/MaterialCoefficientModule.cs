using Carter;
using Modeline.Business.Services;
using Modeline.Entity.DTOs;
using Modeline.Presentation.Filters;

namespace Modeline.Presentation.Modules;

public sealed class MaterialCoefficientModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("/coefficient/material").WithTags("MaterialCoefficients").RequireRateLimiting("fixed");

        app.MapPost(string.Empty, async (
            MaterialCoefficientCreateDTO request,
            MaterialCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<MaterialCoefficientCreateDTO>>();

        app.MapGet("/{id}", async (
            Guid id,
            MaterialCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAsync(id, cancellationToken);
            return Results.Ok(result);
        });

        app.MapGet(string.Empty, async (
            MaterialCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAllAsync(cancellationToken);
            return Results.Ok(result);
        });

        app.MapPut(string.Empty, async (
            MaterialCoefficientUpdateDTO request,
            MaterialCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.UpdateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<MaterialCoefficientUpdateDTO>>();

        app.MapDelete("/{id}", async (
            Guid id,
            MaterialCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.DeleteAsync(id, cancellationToken);
            return Results.Ok(result);
        });
    }
}
