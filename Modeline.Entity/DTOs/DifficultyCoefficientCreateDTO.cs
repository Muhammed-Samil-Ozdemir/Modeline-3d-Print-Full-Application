namespace Modeline.Entity.DTOs;

public sealed record DifficultyCoefficientCreateDTO(
    string Name,
    float Coefficient,
    float LowerLimit);
