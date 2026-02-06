using Modeline.Entity.Abstractions;

namespace Modeline.Entity.Models;



public sealed class Product : BaseEntity
{
    public string CustomerName { get; set; } = default!;
    public float Weight { get; set; }
    public float PrintingTime { get; set; }
    public string Description { get; set; } = default!;

    public Guid DifficultyCoefficientId { get; set; }
    public Guid MaterialCoefficientId { get; set; }

    public DateOnly PrintingDate { get; set; }


    public float FilamentCost { get; set; }
    public float ElectricityCost { get; set; }
    public float TotalCost { get; set; }
    public float MainSalesFee { get; set; }

    public float SalePrice { get; set; }
    public float Profit { get; set; }

    public DifficultyCoefficient DifficultyCoefficient { get; set; } = default!;
    public MaterialCoefficient MaterialCoefficient { get; set; } = default!;

}
