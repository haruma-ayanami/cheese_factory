using System;

namespace cheese_factory.Models;

public class FeedingFact
{
    public int Id { get; set; }
    public DateTime FeedingDate { get; set; }
    public string FeedingTime { get; set; } = string.Empty;
    public decimal IssuedQuantity { get; set; }
    public string? Note { get; set; }

    public int RationId { get; set; }
    public Ration? Ration { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
