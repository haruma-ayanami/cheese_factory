using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class MilkBatch
{
    public int Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime FormationDate { get; set; }
    public decimal TotalVolume { get; set; }
    public string QualityCategory { get; set; } = string.Empty;
    public string BatchStatus { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }

    public int MilkingId { get; set; }
    public Milking? Milking { get; set; }

    public ICollection<MilkBatchComposition> MilkBatchCompositions { get; set; } = new List<MilkBatchComposition>();
}
