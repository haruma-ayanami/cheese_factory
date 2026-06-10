using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Employee
{
    public int Id { get; set; }
    public string PersonnelNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string ActivityFlag { get; set; } = string.Empty;

    public int PersonId { get; set; }
    public Person? Person { get; set; }

    public int PositionId { get; set; }
    public Position? Position { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<AnimalMovement> AnimalMovements { get; set; } = new List<AnimalMovement>();
    public ICollection<FeedingFact> FeedingFacts { get; set; } = new List<FeedingFact>();
    public ICollection<VeterinaryInspection> VeterinaryInspections { get; set; } = new List<VeterinaryInspection>();
    public ICollection<Insemination> Inseminations { get; set; } = new List<Insemination>();
    public ICollection<Milking> Milkings { get; set; } = new List<Milking>();
    public ICollection<ProductionBatch> ProductionBatchesAsTechnologist { get; set; } = new List<ProductionBatch>();
    public ICollection<ProductionBatch> ProductionBatchesAsCheeseMaker { get; set; } = new List<ProductionBatch>();
    public ICollection<FinishedProduct> PackedProducts { get; set; } = new List<FinishedProduct>();
    public ICollection<Order> ManagedOrders { get; set; } = new List<Order>();
    public ICollection<OrderAssembly> OrderAssemblies { get; set; } = new List<OrderAssembly>();
    public ICollection<Shipment> ShipmentsAsDriver { get; set; } = new List<Shipment>();
    public ICollection<Shipment> ShipmentsAsWarehouseman { get; set; } = new List<Shipment>();
}
