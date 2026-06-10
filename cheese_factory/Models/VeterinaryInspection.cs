using System;

namespace cheese_factory.Models;

public class VeterinaryInspection
{
    public int Id { get; set; }
    public DateTime InspectionDate { get; set; }
    public string InspectionType { get; set; } = string.Empty;
    public string FinalHealthStatus { get; set; } = string.Empty;
    public string? Prescriptions { get; set; }
    public string? Note { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
