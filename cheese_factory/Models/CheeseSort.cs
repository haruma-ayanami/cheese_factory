using System.Collections.Generic;

namespace cheese_factory.Models;

public class CheeseSort
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AgingPeriodInDays { get; set; }
    public decimal YieldCoefficient { get; set; }
    public string? Description { get; set; }

    public ICollection<ProductionBatch> ProductionBatches { get; set; } = new List<ProductionBatch>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
