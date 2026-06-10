namespace cheese_factory.Services.Database;

public interface IDatabaseConnectionService
{
    Task<bool> CanConnectAsync();
}
