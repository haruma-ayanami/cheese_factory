using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class ProductionBatch
{
    public int Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime PlannedReadyDate { get; set; }
    public DateTime? ActualReadyDate { get; set; }
    public decimal PlannedWeight { get; set; }
    public decimal? ActualWeight { get; set; }
    public string AgingStatus { get; set; } = string.Empty;
    public string BatchStatus { get; set; } = string.Empty;
    public string? Note { get; set; }

    public int CheeseSortId { get; set; }
    public CheeseSort? CheeseSort { get; set; }

    public int TechnologistEmployeeId { get; set; }
    public Employee? TechnologistEmployee { get; set; }

    public int? CheeseMakerEmployeeId { get; set; }
    public Employee? CheeseMakerEmployee { get; set; }

    public ICollection<MilkBatchComposition> MilkBatchCompositions { get; set; } = new List<MilkBatchComposition>();
    public ICollection<FinishedProduct> FinishedProducts { get; set; } = new List<FinishedProduct>();
}
