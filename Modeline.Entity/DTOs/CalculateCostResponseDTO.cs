namespace Modeline.Entity.DTOs;

public sealed record CalculateCostResponseDTO(
    Guid DifficultyCoefficientId,
    float FilamentCost,
    float ElectricityCost,
    float MainSalesFee,
    float TotalCost,
    float SalePrice,
    float Profit);