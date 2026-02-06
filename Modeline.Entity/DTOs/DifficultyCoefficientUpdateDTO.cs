namespace Modeline.Entity.DTOs;

public sealed record DifficultyCoefficientUpdateDTO(
    Guid Id,
    string Name,
    float Coefficient,
    float LowerLimit);
