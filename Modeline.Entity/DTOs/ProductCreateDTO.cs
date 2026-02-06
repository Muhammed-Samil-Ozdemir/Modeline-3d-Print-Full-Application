namespace Modeline.Entity.DTOs;

public sealed record ProductCreateDTO(
    string CustomerName,
    float Weight,
    float PrintingTime,
    Guid MaterialCoefficientId,
    string Description,
    DateOnly PrintingDate);
 