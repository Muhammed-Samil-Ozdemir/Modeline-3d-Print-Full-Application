using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modeline.DataAccess.Context;
using Modeline.Entity.DTOs;
using Modeline.Entity.Models;
using TS.Result;

namespace Modeline.Business.Services;

public sealed class ProductService(
    ApplicatonDbContext dbContext,
    CalculateCostService calculateCostService,
    IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(ProductCreateDTO request, CancellationToken cancellationToken)
    {
        CalculateCostRequestDTO calculateCostRequestDTO =
            new(
                request.Weight,
                request.PrintingTime,
                request.MaterialCoefficientId
            );

        CalculateCostResponseDTO calculateCostResponsetDTO = (await calculateCostService
            .CalculateAsync(calculateCostRequestDTO, cancellationToken)).Data!;
        
        Product product = new()
        {
            CustomerName = request.CustomerName,
            Weight = request.Weight,
            PrintingTime = request.PrintingTime,
            Description = request.Description,
            DifficultyCoefficientId = calculateCostResponsetDTO.DifficultyCoefficientId,
            MaterialCoefficientId = request.MaterialCoefficientId,
            PrintingDate = request.PrintingDate,
            FilamentCost = calculateCostResponsetDTO.FilamentCost,
            ElectricityCost = calculateCostResponsetDTO.ElectricityCost,
            TotalCost = calculateCostResponsetDTO.TotalCost,
            MainSalesFee = calculateCostResponsetDTO.MainSalesFee,
            SalePrice = calculateCostResponsetDTO.SalePrice,
            Profit = calculateCostResponsetDTO.Profit
        };

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("products");

        return "Created successfully";
    }

    public async Task<Result<Product>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        Product? product = await dbContext.Products.FindAsync(id, cancellationToken);
        if (product is null)
        {
            throw new ArgumentException("Product not found");
        }
        return product;
    }

    public async Task<Result<List<Product>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products = memoryCache.Get<List<Product>>("products");
        if (products is null)
        {
            products =  await dbContext.Products
                .Include(x=>x.DifficultyCoefficient)
                .Include(x=>x.MaterialCoefficient)
                .OrderBy(p => p.CustomerName)
                .ToListAsync(cancellationToken);

            memoryCache.Set("products", products);
        }


        return products;
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Product? product = await dbContext.Products.FindAsync(id, cancellationToken);
        if (product is null)
        {
            throw new ArgumentException("Product not found");
        }
        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("products");

        return "Deleted succesfully";
    }
}
