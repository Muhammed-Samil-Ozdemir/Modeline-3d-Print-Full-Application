using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modeline.DataAccess.Context;
using Modeline.Entity.DTOs;
using Modeline.Entity.Models;
using TS.Result;

namespace Modeline.Business.Services;

public sealed class FixedCostService(
    ApplicatonDbContext dbContext,
    IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(FixedCostCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExist = await dbContext.FixedCosts.AnyAsync(c => c.Name == request.Name, cancellationToken);
        if (isNameExist)
        {
            throw new ArgumentException("This name has been used before!");
        }
        FixedCost fixedCost = new()
        {
            Name = request.Name,
            Cost = request.Cost
        };
        await dbContext.FixedCosts.AddAsync(fixedCost, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("fixedCosts");

        return "Created successfully";
    }

    public async Task<Result<FixedCost>> GetCostByNameAsync(string name,  CancellationToken cancellationToken)
    {
        FixedCost? fixedCost = await dbContext.FixedCosts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (fixedCost is  null)
        {
            throw new ArgumentException("FixedCost not found!");
        }
        return fixedCost;
    }

    public async Task<Result<List<FixedCost>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var fixedCosts = memoryCache.Get<List<FixedCost>>("fixedCosts");
        if (fixedCosts is null)
        {
            fixedCosts = await dbContext.FixedCosts.ToListAsync(cancellationToken);

            memoryCache.Set("fixedCosts", fixedCosts);
        }
        return fixedCosts;
    }

    public async Task<Result<string>> UpdateAsync(FixedCostUpdateDTO request, CancellationToken cancellationToken)
    {
        FixedCost? fixedCost = await dbContext.FixedCosts.FindAsync(request.Id, cancellationToken);
        if (fixedCost is null)
        {
            throw new ArgumentException("FixedCost not found!");
        }

        if (request.Name != fixedCost.Name)
        {
            bool isNameExist = await dbContext.FixedCosts.AnyAsync(c => c.Name == request.Name, cancellationToken);
            if (isNameExist)
            {
                throw new ArgumentException("This name has been used before!");
            }
            fixedCost.Name = request.Name;
        }
        if (request.Cost != fixedCost.Cost)
        {
            fixedCost.Cost = request.Cost;
        }
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("fixedCosts");

        return "Updated successfully";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        FixedCost? fixedCost = await dbContext.FixedCosts.FindAsync(id, cancellationToken);
        if (fixedCost is null)
        {
            throw new ArgumentException("FixedCost not found!");
        }
        dbContext.FixedCosts.Remove(fixedCost);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("fixedCosts");

        return "Deleted successfully";
    }
}
