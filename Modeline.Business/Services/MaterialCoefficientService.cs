using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modeline.DataAccess.Context;
using Modeline.Entity.DTOs;
using Modeline.Entity.Models;
using TS.Result;

namespace Modeline.Business.Services;

public sealed class MaterialCoefficientService(
    ApplicatonDbContext dbContext,
    IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(MaterialCoefficientCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExist = await dbContext.MaterialCoefficients.AnyAsync(c => c.Name == request.Name, cancellationToken);
        if (isNameExist)
        {
            throw new ArgumentException("This name has been used before!");
        }
        MaterialCoefficient materialCoefficient = new()
        {
            Name = request.Name,
            Coefficient = request.Coefficient,
            IsActive = request.IsActive,
        };
        await dbContext.MaterialCoefficients.AddAsync(materialCoefficient, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("materialCoefficients");

        return "Created succesfully";
    }

    public async Task<Result<MaterialCoefficient>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        MaterialCoefficient? materialCoefficient = await dbContext.MaterialCoefficients.FindAsync(id, cancellationToken);
        if (materialCoefficient is null)
        {
            throw new ArgumentException("MaterialCoefficient not found");
        }
        return materialCoefficient;
    }

    public async Task<Result<List<MaterialCoefficient>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var materialCoefficient = memoryCache.Get<List<MaterialCoefficient>>("materialCoefficients");
        if (materialCoefficient is null)
        {
            materialCoefficient = await dbContext.MaterialCoefficients.ToListAsync(cancellationToken);

            memoryCache.Set("materialCoefficients", materialCoefficient);
        }
        
        return materialCoefficient;
    }

    public async Task<Result<string>> UpdateAsync(MaterialCoefficientUpdateDTO request, CancellationToken cancellationToken)
    {
        MaterialCoefficient? materialCoefficient = await dbContext.MaterialCoefficients
            .FindAsync(request.Id, cancellationToken);
        if (materialCoefficient is null)
        {
            throw new ArgumentException("MaterialCoefficient not found!");
        }

        if (request.Name != materialCoefficient.Name)
        {
            bool isNameExist = await dbContext.MaterialCoefficients.AnyAsync(c => c.Name == request.Name, cancellationToken);
            if (isNameExist)
            {
                throw new ArgumentException("This name has been used before!");
            }
            materialCoefficient.Name = request.Name;
        }
        if (request.Coefficient != materialCoefficient.Coefficient)
        {
            materialCoefficient.Coefficient = request.Coefficient;
        }
        if (request.IsActive != materialCoefficient.IsActive)
        {
            materialCoefficient.IsActive = request.IsActive;
        }
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("materialCoefficients");

        return "Updated succesfully";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        MaterialCoefficient? materialCoefficient = await dbContext.MaterialCoefficients
            .FindAsync(id, cancellationToken);
        if (materialCoefficient is null)
        {
            throw new ArgumentException("MaterialCoefficient not found!");
        }
        dbContext.MaterialCoefficients.Remove(materialCoefficient);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("materialCoefficients");

        return "Deleted succesfully";
    }
}