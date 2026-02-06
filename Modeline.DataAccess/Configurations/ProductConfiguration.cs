using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modeline.Entity.Models;

namespace Modeline.DataAccess.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne(p => p.DifficultyCoefficient)
            .WithMany()
            .HasForeignKey(p => p.DifficultyCoefficientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.MaterialCoefficient)
            .WithMany()
            .HasForeignKey(p => p.MaterialCoefficientId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
