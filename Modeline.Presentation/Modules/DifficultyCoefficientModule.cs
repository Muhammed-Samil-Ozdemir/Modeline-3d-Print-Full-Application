using Carter;
using Modeline.Business.Services;
using Modeline.Entity.DTOs;
using Modeline.Presentation.Filters;

namespace Modeline.Presentation.Modules;

public sealed class DifficultyCoefficientModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("/coefficient/difficulty").WithTags("DifficultyCoefficients").RequireRateLimiting("fixed");

        app.MapPost(string.Empty, async (
            DifficultyCoefficientCreateDTO request,
            DifficultyCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<DifficultyCoefficientCreateDTO>>();

        app.MapGet("/{limit}", async (
            float limit,
            DifficultyCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetByLimitAsync(limit, cancellationToken);
            return Results.Ok(result);
        });

        app.MapGet(string.Empty, async (
            DifficultyCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAllAsync(cancellationToken);
            return Results.Ok(result);
        });

        app.MapPut(string.Empty, async (
            DifficultyCoefficientUpdateDTO request,
            DifficultyCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.UpdateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<DifficultyCoefficientUpdateDTO>>();

        app.MapDelete("/{id}", async (
            Guid id,
            DifficultyCoefficientService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.DeleteAsync(id, cancellationToken);
            return Results.Ok(result);
        });
    }
}
