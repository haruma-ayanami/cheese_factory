using System.Windows;
using cheese_factory.Data;
using cheese_factory.Views.Common;
using Microsoft.EntityFrameworkCore;

namespace cheese_factory.Services.Crud;

public class EntityEditorService : IEntityEditorService
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;

    public EntityEditorService(IDbContextFactory<CheeseFactoryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public bool Edit<TEntity>(TEntity entity, string title) where TEntity : class
    {
        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive)
            ?? Application.Current.MainWindow;

        using var context = _contextFactory.CreateDbContext();
        var window = new EntityEditWindow(context, entity, title)
        {
            Owner = owner
        };

        return window.ShowDialog() == true;
    }
}
