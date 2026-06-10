using System.Collections.Generic;

namespace cheese_factory.Models;

public class OrderItem
{
    public int Id { get; set; }
    public decimal RequestedWeight { get; set; }
    public int? PackageQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? ItemAmount { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int CheeseSortId { get; set; }
    public CheeseSort? CheeseSort { get; set; }

    public ICollection<OrderAssembly> OrderAssemblies { get; set; } = new List<OrderAssembly>();
}
