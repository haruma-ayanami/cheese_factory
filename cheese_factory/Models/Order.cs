using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? PlannedShipmentDate { get; set; }
    public string? DeliveryMethod { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal? OrderAmount { get; set; }
    public decimal? PaymentAmount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? Note { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? ContractId { get; set; }
    public Contract? Contract { get; set; }

    public int ManagerEmployeeId { get; set; }
    public Employee? ManagerEmployee { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
