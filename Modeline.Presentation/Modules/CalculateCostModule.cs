using Carter;
using Modeline.Business.Services;
using Modeline.Entity.DTOs;
using Modeline.Presentation.Filters;

namespace Modeline.Presentation.Modules;

public sealed class CalculateCostModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("/calculatecost").WithTags("CalculateCost").RequireRateLimiting("fixed");

        app.MapPost(string.Empty, async (
            CalculateCostRequestDTO request,
            CalculateCostService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CalculateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<CalculateCostRequestDTO>>();
    }
}