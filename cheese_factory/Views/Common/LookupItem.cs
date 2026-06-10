namespace cheese_factory.Views.Common;

public sealed class LookupItem
{
    public LookupItem(object? id, string display)
    {
        Id = id;
        Display = display;
    }

    public object? Id { get; }
    public string Display { get; }
}
