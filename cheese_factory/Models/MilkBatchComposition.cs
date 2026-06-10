namespace cheese_factory.Models;

public class MilkBatchComposition
{
    public int Id { get; set; }
    public decimal MilkVolume { get; set; }

    public int ProductionBatchId { get; set; }
    public ProductionBatch? ProductionBatch { get; set; }

    public int MilkBatchId { get; set; }
    public MilkBatch? MilkBatch { get; set; }
}
