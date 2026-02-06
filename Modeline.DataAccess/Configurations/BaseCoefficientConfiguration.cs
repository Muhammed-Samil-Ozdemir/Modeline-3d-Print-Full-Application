using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modeline.Entity.Abstractions;

namespace Modeline.DataAccess.Configurations;

internal sealed class BaseCoefficientConfiguration : IEntityTypeConfiguration<BaseCoefficient>
{
    public void Configure(EntityTypeBuilder<BaseCoefficient> builder)
    {
        builder.HasIndex(i => i.Name)
            .IsUnique();
    }
}
