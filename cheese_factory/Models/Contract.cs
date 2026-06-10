using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Contract
{
    public int Id { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? ContractScan { get; set; }
    public string? Requisites { get; set; }
    public string ContractStatus { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
