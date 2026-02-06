using Modeline.Entity.Abstractions;

namespace Modeline.Entity.Models;

public sealed class FixedCost : BaseEntity
{
    public string Name { get; set; } = default!;
    public float Cost { get; set; }
}
