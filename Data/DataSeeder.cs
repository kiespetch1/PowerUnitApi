using Microsoft.EntityFrameworkCore;
using TestApi.Abstractions;
using TestApi.Entities;

namespace TestApi.Data;

/// <summary>
///     Инициализатор данных для DatabaseContext
/// </summary>
public class DataSeeder : DataSeederBase<DatabaseContext>
{
    /// <summary>
    ///     Конструктор инициализатора данных
    /// </summary>
    /// <param name="context">Контекст базы данных</param>
    public DataSeeder(DatabaseContext context) : base(context)
    {
    }

    /// <summary>
    ///     Инициализация данных в базе данных
    /// </summary>
    public override async Task SeedAsync()
    {
        if (!await Context.Roles.AnyAsync())
        {
            await SeedRolesAsync();
        }

        if (!await Context.Users.AnyAsync())
        {
            await SeedUsersAsync();
        }

        await Context.SaveChangesAsync();
    }

    /// <summary>
    ///     Инициализация ролей
    /// </summary>
    private async Task SeedRolesAsync()
    {
        var roles = new List<Role>
        {
            new() { Name = "Admin", CreatedAt = DateTime.UtcNow },
            new() { Name = "User", CreatedAt = DateTime.UtcNow }
        };

        await Context.Roles.AddRangeAsync(roles);
        await Context.SaveChangesAsync();
    }

    /// <summary>
    ///     Инициализация пользователей
    /// </summary>
    private async Task SeedUsersAsync()
    {
        var adminRole = await Context.Roles.FirstAsync(r => r.Name == "Admin");
        var userRole = await Context.Roles.FirstAsync(r => r.Name == "User");

        var users = new List<User>
        {
            new()
            {
                FullName = "Admin User",
                Email = "admin@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                FullName = "Regular User",
                Email = "user@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"),
                CreatedAt = DateTime.UtcNow
            }
        };

        await Context.Users.AddRangeAsync(users);
        await Context.SaveChangesAsync();

        var adminUser = await Context.Users.FirstAsync(u => u.Email == "admin@test.com");
        var regularUser = await Context.Users.FirstAsync(u => u.Email == "user@test.com");

        var userRoles = new List<UserRole>
        {
            new()
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                AssignedAt = DateTime.UtcNow
            },
            new()
            {
                UserId = regularUser.Id,
                RoleId = userRole.Id,
                AssignedAt = DateTime.UtcNow
            }
        };

        await Context.UserRoles.AddRangeAsync(userRoles);
    }
}