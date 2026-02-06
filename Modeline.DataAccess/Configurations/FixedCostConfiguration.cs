using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modeline.Entity.Models;

namespace Modeline.DataAccess.Configurations;

internal sealed class FixedCostConfiguration : IEntityTypeConfiguration<FixedCost>
{
    public void Configure(EntityTypeBuilder<FixedCost> builder)
    {
        builder.Property(x => x.Name)
               .HasMaxLength(100)
               .IsRequired();

        builder.HasIndex(i => i.Name)
               .IsUnique();
    }
}