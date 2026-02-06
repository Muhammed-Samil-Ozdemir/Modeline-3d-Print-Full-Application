using Modeline.Entity.Abstractions;

namespace Modeline.Entity.Models;

public sealed class DifficultyCoefficient : BaseCoefficient
{
    public float LowerLimit { get; set; }
}