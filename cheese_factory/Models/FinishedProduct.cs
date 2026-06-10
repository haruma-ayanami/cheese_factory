using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class FinishedProduct
{
    public int Id { get; set; }
    public string PackageNumber { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public DateTime PackagingDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string CurrentStatus { get; set; } = string.Empty;
    public string StoragePlace { get; set; } = string.Empty;
    public decimal? AccountingPrice { get; set; }

    public int ProductionBatchId { get; set; }
    public ProductionBatch? ProductionBatch { get; set; }

    public int? PackerEmployeeId { get; set; }
    public Employee? PackerEmployee { get; set; }

    public ICollection<OrderAssembly> OrderAssemblies { get; set; } = new List<OrderAssembly>();
}
