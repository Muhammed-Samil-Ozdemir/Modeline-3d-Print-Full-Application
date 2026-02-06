using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modeline.DataAccess.Context;
using Modeline.Entity.DTOs;
using Modeline.Entity.Models;
using TS.Result;

namespace Modeline.Business.Services;

public sealed class DifficultyCoefficientService(
    ApplicatonDbContext dbContext,
    IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(DifficultyCoefficientCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExist = await dbContext.DifficultyCoefficients.AnyAsync(c => c.Name == request.Name, cancellationToken);
        if (isNameExist)
        {
            throw new ArgumentException("This name has been used before!");
        }
        DifficultyCoefficient difficultyCoefficient = new()
        {
            Name = request.Name,
            Coefficient = request.Coefficient,
            LowerLimit = request.LowerLimit,
        };
        await dbContext.DifficultyCoefficients.AddAsync(difficultyCoefficient, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("difficultyCoefficients");

        return "Created successfully";
    }

    public async Task<Result<DifficultyCoefficient>> GetByLimitAsync(float limit, CancellationToken cancellationToken)
    {
        DifficultyCoefficient? difficultyCoefficient =
        await dbContext.DifficultyCoefficients
            .AsNoTracking()
            .Where(x => x.LowerLimit <= limit)
            .OrderByDescending(x => x.LowerLimit)
            .FirstOrDefaultAsync(cancellationToken);
        if (difficultyCoefficient is null)
        {
            throw new ArgumentException("DifficultyCoefficient not found!");
        }
        return difficultyCoefficient;
    }

    public async Task<Result<List<DifficultyCoefficient>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var difficultyCoefficients = memoryCache.Get<List<DifficultyCoefficient>>("difficultyCoefficients");

        if (difficultyCoefficients is null)
        {
            difficultyCoefficients = await dbContext.DifficultyCoefficients.ToListAsync(cancellationToken);

            memoryCache.Set("difficultyCoefficients", difficultyCoefficients);
        }
        return difficultyCoefficients;
    }

    public async Task<Result<string>> UpdateAsync(DifficultyCoefficientUpdateDTO request, CancellationToken cancellationToken)
    {
        DifficultyCoefficient? difficultyCoefficient = await dbContext.DifficultyCoefficients
            .FindAsync(request.Id, cancellationToken);
        if (difficultyCoefficient is null)
        {
            throw new ArgumentException("DifficultyCoefficient not found!");
        }

        if (request.Name != difficultyCoefficient.Name)
        {
            bool isNameExist = await dbContext.DifficultyCoefficients.AnyAsync(c => c.Name == request.Name, cancellationToken);
            if (isNameExist)
            {
                throw new ArgumentException("This name has been used before!");
            }
            difficultyCoefficient.Name = request.Name;
        }
        if (request.Coefficient != difficultyCoefficient.Coefficient)
        {
            difficultyCoefficient.Coefficient = request.Coefficient;
        }
        if (request.LowerLimit != difficultyCoefficient.LowerLimit)
        {
            difficultyCoefficient.LowerLimit = request.LowerLimit;
        }
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("difficultyCoefficients");

        return "Updated successfully";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        DifficultyCoefficient? difficultyCoefficient = await dbContext.DifficultyCoefficients.FindAsync(id, cancellationToken);
        if (difficultyCoefficient is null)
        {
            throw new ArgumentException("DifficultyCoefficient not found!");
        }
        dbContext.DifficultyCoefficients.Remove(difficultyCoefficient);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("difficultyCoefficients");

        return "Deleted successfully";
    }
}
