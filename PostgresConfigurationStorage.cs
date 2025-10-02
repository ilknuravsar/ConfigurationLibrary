using ConfigurationLibrary;
using Microsoft.EntityFrameworkCore;

public class PostgresConfigurationStorage : IConfigurationStorage
{
    private readonly string _connectionString;

    public PostgresConfigurationStorage(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<ConfigurationItem>> GetActiveConfigurationsAsync(string applicationName)
    {
        await using var context = new ConfigurationDbContext(_connectionString);
        return await context.Configurations
            .Where(c => c.IsActive && c.ApplicationName == applicationName)
            .ToListAsync();
    }
}
