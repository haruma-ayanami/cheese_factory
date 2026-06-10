using System;

namespace cheese_factory.Models;

public class OrderAssembly
{
    public int Id { get; set; }
    public DateTime AssemblyDate { get; set; }
    public int QuantityTransferred { get; set; }
    public decimal WeightTransferred { get; set; }
    public string? Note { get; set; }

    public int OrderItemId { get; set; }
    public OrderItem? OrderItem { get; set; }

    public int FinishedProductId { get; set; }
    public FinishedProduct? FinishedProduct { get; set; }

    public int WarehousemanEmployeeId { get; set; }
    public Employee? WarehousemanEmployee { get; set; }
}
