using System.Collections.Generic;

namespace cheese_factory.Models;

public class Customer
{
    public int Id { get; set; }
    public string CustomerType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? LegalType { get; set; }
    public string? TaxNumber { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? DeliverySchedule { get; set; }
    public string ActivityFlag { get; set; } = string.Empty;

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
