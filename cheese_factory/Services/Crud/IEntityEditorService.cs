namespace cheese_factory.Services.Crud;

public interface IEntityEditorService
{
    bool Edit<TEntity>(TEntity entity, string title) where TEntity : class;
}
