using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TestApi.Abstractions;
using TestApi.Entities;

namespace TestApi.Data;

public class DatabaseContext : DbContext, IMigrationDatabase
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    public DbSet<Station> Stations { get; set; }
    
    public DbSet<PowerUnit> PowerUnits { get; set; }
    
    public DbSet<User> Users { get; set; }
    
    public DbSet<Role> Roles { get; set; }
    
    public DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
    
    /// <summary>
    ///     Применение миграций к БД
    /// </summary>
    public async Task MigrateAsync()
    {
        await Database.MigrateAsync();
    }
}