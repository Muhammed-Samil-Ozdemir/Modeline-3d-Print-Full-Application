namespace Modeline.Entity.DTOs;

public sealed record MaterialCoefficientCreateDTO(
    string Name,
    float Coefficient,
    bool IsActive);
