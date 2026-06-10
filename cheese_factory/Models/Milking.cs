using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Milking
{
    public int Id { get; set; }
    public DateTime MilkingDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string? EndTime { get; set; }
    public string? Note { get; set; }

    public int SectorId { get; set; }
    public Sector? Sector { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public ICollection<MilkYield> MilkYields { get; set; } = new List<MilkYield>();
    public ICollection<MilkBatch> MilkBatches { get; set; } = new List<MilkBatch>();
}
