using System;

namespace cheese_factory.Models;

public class Insemination
{
    public int Id { get; set; }
    public DateTime InseminationDate { get; set; }
    public string GeneticMaterial { get; set; } = string.Empty;
    public string? PregnancyResult { get; set; }
    public DateTime? ResultCheckDate { get; set; }
    public string? Note { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
