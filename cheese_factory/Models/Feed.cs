using System.Collections.Generic;

namespace cheese_factory.Models;

public class Feed
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FeedType { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;

    public ICollection<Ration> Rations { get; set; } = new List<Ration>();
}
