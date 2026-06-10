using System.Collections.ObjectModel;

namespace cheese_factory.ViewModels;

public class NavigationGroup
{
    public string Title { get; set; } = string.Empty;
    public ObservableCollection<NavigationMenuItem> Items { get; set; } = new();
}

public class NavigationMenuItem
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
