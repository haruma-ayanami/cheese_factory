using System;

namespace cheese_factory.Models;

public class Shipment
{
    public int Id { get; set; }
    public DateTime ShipmentDate { get; set; }
    public string DeliveryMethod { get; set; } = string.Empty;
    public string? VeterinaryCertificateNumber { get; set; }
    public string ShipmentStatus { get; set; } = string.Empty;
    public decimal? ActualDeliveryCost { get; set; }
    public string? Note { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int? DriverEmployeeId { get; set; }
    public Employee? DriverEmployee { get; set; }

    public int WarehousemanEmployeeId { get; set; }
    public Employee? WarehousemanEmployee { get; set; }
}
