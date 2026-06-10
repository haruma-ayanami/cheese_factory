using System;

namespace cheese_factory.Models;

public class AnimalMovement
{
    public int Id { get; set; }
    public DateTime MovementDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    public int? SectorFromId { get; set; }
    public Sector? SectorFrom { get; set; }

    public int SectorToId { get; set; }
    public Sector? SectorTo { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
