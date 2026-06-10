namespace cheese_factory.Models;

public class MilkYield
{
    public int Id { get; set; }
    public decimal MilkVolume { get; set; }
    public string? Note { get; set; }

    public int MilkingId { get; set; }
    public Milking? Milking { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }
}
