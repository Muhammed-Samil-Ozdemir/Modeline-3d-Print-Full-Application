using Carter;
using Modeline.Business.Services;
using Modeline.Entity.DTOs;
using Modeline.Presentation.Filters;

namespace Modeline.Presentation.Modules;

public sealed class ProductModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("/product").WithTags("Products").RequireRateLimiting("fixed");

        app.MapPost(string.Empty, async (
            ProductCreateDTO request,
            ProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return Results.Ok(result);
        }).AddEndpointFilter<ValidationFilter<ProductCreateDTO>>();

        app.MapGet("/{id}", async (
            Guid id,
            ProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAsync(id, cancellationToken);
            return Results.Ok(result);
        });

        app.MapGet(string.Empty, async (
            ProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetAllAsync(cancellationToken);
            return Results.Ok(result);
        });

        app.MapDelete("/{id}", async (
            Guid id,
            ProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.DeleteAsync(id, cancellationToken);
            return Results.Ok(result);
        });
    }
}
