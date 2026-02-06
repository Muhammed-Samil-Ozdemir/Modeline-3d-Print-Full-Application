namespace Modeline.Entity.DTOs;

public sealed record MaterialCoefficientUpdateDTO(
    Guid Id,
    string Name,
    float Coefficient,
    bool IsActive);