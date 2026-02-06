namespace Modeline.Entity.Abstractions;

public abstract class BaseCoefficient : BaseEntity
{
    public string Name { get; set; } = default!;
    public float Coefficient { get; set; }
}
