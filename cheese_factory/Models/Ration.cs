using System;
using System.Collections.Generic;

namespace cheese_factory.Models;

public class Ration
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal FeedQuantity { get; set; }
    public int FeedingsPerDay { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public int SectorId { get; set; }
    public Sector? Sector { get; set; }

    public int FeedId { get; set; }
    public Feed? Feed { get; set; }

    public ICollection<FeedingFact> FeedingFacts { get; set; } = new List<FeedingFact>();
}
