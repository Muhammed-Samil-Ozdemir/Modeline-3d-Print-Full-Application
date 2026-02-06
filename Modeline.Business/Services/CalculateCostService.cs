using Modeline.Entity.DTOs;
using Modeline.Entity.Models;
using TS.Result;

namespace Modeline.Business.Services;

public sealed class CalculateCostService(FixedCostService fixedCostService,
    DifficultyCoefficientService difficultyCoefficientService,
    MaterialCoefficientService materialCoefficientService)
{
    public async Task<Result<CalculateCostResponseDTO>> CalculateAsync(
        CalculateCostRequestDTO calculateCostRequestDTO,
        CancellationToken cancellationToken)
    {
        FixedCost filamentCostPerKg = (await fixedCostService.GetCostByNameAsync("FilamentCostPerKg", cancellationToken)).Data!;
        FixedCost hourlyKwConsumption = (await fixedCostService.GetCostByNameAsync("HourlyKwConsumption", cancellationToken)).Data!;
        FixedCost kwhPrice = (await fixedCostService.GetCostByNameAsync("KwhPrice", cancellationToken)).Data!;
        FixedCost hourlyPrintingFee = (await fixedCostService.GetCostByNameAsync("HourlyPrintingFee", cancellationToken)).Data!;
        FixedCost hourlyPrintingMultiplier = (await fixedCostService.GetCostByNameAsync("HourlyPrintingMultiplier", cancellationToken)).Data!;
        FixedCost setupFee = (await fixedCostService.GetCostByNameAsync("SetupFee", cancellationToken)).Data!;
        FixedCost profitRate = (await fixedCostService.GetCostByNameAsync("ProfitRate", cancellationToken)).Data!;
        FixedCost costPerGram = (await fixedCostService.GetCostByNameAsync("CostPerGram", cancellationToken)).Data!;
        float weight = calculateCostRequestDTO.Weight; 
        float printingTime = calculateCostRequestDTO.PrintingTime;
        float printingTimeHourly = printingTime / 60;
        Guid materialCoefficientId = calculateCostRequestDTO.MaterialCoefficientId;

        float limit = printingTime / weight;

        DifficultyCoefficient difficultyCoefficient = (await difficultyCoefficientService.GetByLimitAsync(limit, cancellationToken)).Data!;
        MaterialCoefficient materialCoefficient = (await materialCoefficientService.GetAsync(materialCoefficientId, cancellationToken)).Data!;

        float filamentCost =
            (weight / 1000) * 
            filamentCostPerKg.Cost;

        float electricityCost =
            printingTimeHourly   *
            hourlyKwConsumption.Cost *
            (kwhPrice.Cost / 10);

        float totalCost =
            filamentCost +
            electricityCost +
            setupFee.Cost;

        float mainSalesFee =
            ((printingTimeHourly * hourlyPrintingFee.Cost) +
            (weight * costPerGram.Cost)) *
            hourlyPrintingMultiplier.Cost *
            difficultyCoefficient.Coefficient *
            materialCoefficient.Coefficient;

        float salePrice =
            (totalCost + mainSalesFee) * 
            profitRate.Cost;

        float profit =
            salePrice - totalCost;

        CalculateCostResponseDTO response =
            new(
                difficultyCoefficient.Id,
                filamentCost,
                electricityCost,
                mainSalesFee,
                totalCost,
                salePrice,
                profit
            );

        return response;
    }
}
