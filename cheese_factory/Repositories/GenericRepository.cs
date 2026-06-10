using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using cheese_factory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace cheese_factory.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;

    public GenericRepository(IDbContextFactory<CheeseFactoryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public IQueryable<TEntity> Query()
    {
        // Метод оставлен для расширения проекта. Основные экраны используют GetAllAsync/FindAsync,
        // чтобы DbContext не жил дольше одной операции и не возникали ошибки отслеживания EF Core.
        var context = _contextFactory.CreateDbContext();
        return context.Set<TEntity>().AsNoTracking();
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(params object[] keyValues)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.Set<TEntity>().FindAsync(keyValues);

        if (entity is not null)
        {
            context.Entry(entity).State = EntityState.Detached;
        }

        return entity;
    }

    public async Task AddAsync(TEntity entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.Set<TEntity>().AddAsync(entity);
        await context.SaveChangesAsync();
        DetachAllEntries(context);
    }

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var keyValues = GetPrimaryKeyValues(context, entity);

        if (!HasValidKeyValues(keyValues))
        {
            return false;
        }

        var existingEntity = await context.Set<TEntity>().FindAsync(keyValues);
        if (existingEntity is null)
        {
            return false;
        }

        context.Entry(existingEntity).CurrentValues.SetValues(entity);

        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        finally
        {
            DetachAllEntries(context);
        }
    }

    public async Task<bool> DeleteAsync(TEntity entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var keyValues = GetPrimaryKeyValues(context, entity);

        if (!HasValidKeyValues(keyValues))
        {
            return false;
        }

        var existingEntity = await context.Set<TEntity>().FindAsync(keyValues);
        if (existingEntity is null)
        {
            return false;
        }

        var blockers = await GetDeleteBlockersAsync(context, keyValues);
        if (blockers.Count > 0)
        {
            throw new InvalidOperationException(
                "Нельзя удалить запись, потому что она используется в других разделах: " +
                string.Join(", ", blockers.Take(6)) +
                (blockers.Count > 6 ? " и др." : string.Empty) +
                ". Сначала удалите или измените связанные записи, затем повторите удаление.");
        }

        context.Set<TEntity>().Remove(existingEntity);

        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        finally
        {
            DetachAllEntries(context);
        }
    }

    public async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();
    }

    private static object[] GetPrimaryKeyValues(DbContext context, TEntity entity)
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"Тип {typeof(TEntity).Name} не зарегистрирован в DbContext.");

        var primaryKey = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException($"Для типа {typeof(TEntity).Name} не задан первичный ключ.");

        return primaryKey.Properties
            .Select(property => property.PropertyInfo?.GetValue(entity))
            .Where(value => value is not null)
            .Cast<object>()
            .ToArray();
    }

    private static bool HasValidKeyValues(object[] keyValues)
    {
        if (keyValues.Length == 0)
        {
            return false;
        }

        return keyValues.All(value => value switch
        {
            int intValue => intValue > 0,
            long longValue => longValue > 0,
            Guid guidValue => guidValue != Guid.Empty,
            string stringValue => !string.IsNullOrWhiteSpace(stringValue),
            _ => true
        });
    }

    private async Task<List<string>> GetDeleteBlockersAsync(CheeseFactoryDbContext context, object[] keyValues)
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity));
        var primaryKey = entityType?.FindPrimaryKey();

        if (entityType is null || primaryKey is null || primaryKey.Properties.Count != 1 || keyValues.Length != 1)
        {
            return new List<string>();
        }

        var blockers = new List<string>();
        foreach (var foreignKey in context.Model.GetEntityTypes()
                     .SelectMany(type => type.GetForeignKeys())
                     .Where(foreignKey => foreignKey.PrincipalEntityType == entityType)
                     .Where(foreignKey => foreignKey.Properties.Count == 1))
        {
            if (await HasDependentRowsAsync(context, foreignKey, keyValues[0]))
            {
                var dependentTableName = foreignKey.DeclaringEntityType.GetTableName() ?? foreignKey.DeclaringEntityType.ClrType.Name;
                blockers.Add(dependentTableName);
            }
        }

        return blockers.Distinct().ToList();
    }

    private static async Task<bool> HasDependentRowsAsync(DbContext context, IForeignKey foreignKey, object keyValue)
    {
        var dependentEntityType = foreignKey.DeclaringEntityType;
        var fkProperty = foreignKey.Properties[0];
        var tableName = dependentEntityType.GetTableName();

        if (string.IsNullOrWhiteSpace(tableName))
        {
            return false;
        }

        var storeObject = StoreObjectIdentifier.Table(tableName, dependentEntityType.GetSchema());
        var columnName = fkProperty.GetColumnName(storeObject) ?? fkProperty.GetColumnName();

        if (string.IsNullOrWhiteSpace(columnName))
        {
            return false;
        }

        var formattedTableName = FormatTableName(dependentEntityType.GetSchema(), tableName);
        var formattedColumnName = QuoteSqlIdentifier(columnName);

        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.CommandText = $"SELECT TOP(1) 1 FROM {formattedTableName} WHERE {formattedColumnName} = @id";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@id";
        parameter.Value = keyValue;
        command.Parameters.Add(parameter);

        var shouldClose = command.Connection?.State != ConnectionState.Open;
        if (shouldClose)
        {
            await context.Database.OpenConnectionAsync();
        }

        try
        {
            var result = await command.ExecuteScalarAsync();
            return result is not null && result != DBNull.Value;
        }
        finally
        {
            if (shouldClose)
            {
                await context.Database.CloseConnectionAsync();
            }
        }
    }

    private static string FormatTableName(string? schema, string tableName)
    {
        return string.IsNullOrWhiteSpace(schema)
            ? QuoteSqlIdentifier(tableName)
            : $"{QuoteSqlIdentifier(schema)}.{QuoteSqlIdentifier(tableName)}";
    }

    private static string QuoteSqlIdentifier(string value)
    {
        return $"[{value.Replace("]", "]]", StringComparison.Ordinal)}]";
    }

    private static void DetachAllEntries(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries().ToList())
        {
            entry.State = EntityState.Detached;
        }
    }
}
