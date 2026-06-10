using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Animal
{
    public int Id { get; set; }
    public string InventoryNumber { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public string Sex { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public decimal? Weight { get; set; }
    public string HealthStatus { get; set; } = string.Empty;
    public string CurrentStatus { get; set; } = string.Empty;
    public DateTime ArrivalDate { get; set; }

    public int SectorId { get; set; }
    public Sector? Sector { get; set; }

    public ICollection<AnimalMovement> Movements { get; set; } = new List<AnimalMovement>();
    public ICollection<VeterinaryInspection> VeterinaryInspections { get; set; } = new List<VeterinaryInspection>();
    public ICollection<Insemination> Inseminations { get; set; } = new List<Insemination>();
    public ICollection<MilkYield> MilkYields { get; set; } = new List<MilkYield>();
}
