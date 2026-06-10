using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace cheese_factory.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CheeseFactoryDbContext>
{
    public CheeseFactoryDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=localhost;Database=cheese_factory;Trusted_Connection=True;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<CheeseFactoryDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new CheeseFactoryDbContext(optionsBuilder.Options);
    }
}
