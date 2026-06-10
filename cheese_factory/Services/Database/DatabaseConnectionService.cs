using cheese_factory.Data;
using Microsoft.EntityFrameworkCore;

namespace cheese_factory.Services.Database;

public class DatabaseConnectionService : IDatabaseConnectionService
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;

    public DatabaseConnectionService(IDbContextFactory<CheeseFactoryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<bool> CanConnectAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Database.CanConnectAsync();
    }
}
