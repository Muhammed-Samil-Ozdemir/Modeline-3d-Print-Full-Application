using Carter;
using Modeline.Business.Services;
using Modeline.Entity.DTOs;
using Modeline.Presentation.Filters;

namespace Modeline.Presentation.Modules;

public sealed class FixedCostModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("/fixedcosts").WithTags("FixedCosts").RequireRateLimiting("fixed");

        app.MapPost(string.Empty, async (
            FixedCostCreateDTO request,
            FixedCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<FixedCostCreateDTO>>();

        app.MapGet("/{name}", async (
            string name,
            FixedCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetCostByNameAsync(name, cancellationToken);
            return Results.Ok(result);
        });

        app.MapGet(string.Empty, async (
            FixedCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAllAsync(cancellationToken);
            return Results.Ok(result);
        });

        app.MapPut(string.Empty, async (
            FixedCostUpdateDTO request,
            FixedCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.UpdateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<FixedCostUpdateDTO>>();

        app.MapDelete("/{id}", async (
            Guid id,
            FixedCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.DeleteAsync(id, cancellationToken);
            return Results.Ok(result);
        });
    }
}
