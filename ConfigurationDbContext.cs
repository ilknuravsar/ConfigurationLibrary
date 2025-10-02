using ConfigurationLibrary;
using Microsoft.EntityFrameworkCore;


public class ConfigurationDbContext : DbContext
{
    public DbSet<ConfigurationItem> Configurations { get; set; } = null!;

    private readonly string _connectionString;

    public ConfigurationDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConfigurationItem>().ToTable("Configurations");
        modelBuilder.Entity<ConfigurationItem>().HasKey(c => c.Id);
        modelBuilder.Entity<ConfigurationItem>().Property(c => c.Name).IsRequired();
        modelBuilder.Entity<ConfigurationItem>().Property(c => c.Type).IsRequired();
        modelBuilder.Entity<ConfigurationItem>().Property(c => c.Value).IsRequired();
        modelBuilder.Entity<ConfigurationItem>().Property(c => c.ApplicationName).IsRequired();
    }
}
