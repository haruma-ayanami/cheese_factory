using Microsoft.EntityFrameworkCore;

namespace cheese_factory.Data;

public static class DbInitializer
{
    public static async Task EnsureDatabaseAsync(CheeseFactoryDbContext context)
    {
        await context.Database.MigrateAsync();
    }
}
