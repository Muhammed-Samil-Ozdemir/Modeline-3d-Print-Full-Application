using Microsoft.EntityFrameworkCore;
using Modeline.Entity.Models;

namespace Modeline.DataAccess.Context;

public sealed class ApplicatonDbContext : DbContext
{
    public ApplicatonDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<FixedCost> FixedCosts { get; set; }
    public DbSet<DifficultyCoefficient> DifficultyCoefficients { get; set; }
    public DbSet<MaterialCoefficient> MaterialCoefficients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicatonDbContext).Assembly);
    }
}
