namespace Modeline.Entity.DTOs;

public sealed record CalculateCostRequestDTO(
    float Weight,
    float PrintingTime,
    Guid MaterialCoefficientId);
