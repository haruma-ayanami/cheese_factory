using System.Collections.Generic;

namespace cheese_factory.Models;

public class Sector
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string AnimalType { get; set; } = string.Empty;
    public string MilkingFlag { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    public ICollection<Ration> Rations { get; set; } = new List<Ration>();
    public ICollection<Milking> Milkings { get; set; } = new List<Milking>();
    public ICollection<AnimalMovement> MovementsFrom { get; set; } = new List<AnimalMovement>();
    public ICollection<AnimalMovement> MovementsTo { get; set; } = new List<AnimalMovement>();
}
