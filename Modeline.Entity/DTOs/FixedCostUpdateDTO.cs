namespace Modeline.Entity.DTOs;

public sealed record FixedCostUpdateDTO(
    Guid Id,
    string Name,
    float Cost);