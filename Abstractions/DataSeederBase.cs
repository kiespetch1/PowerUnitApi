using Microsoft.EntityFrameworkCore;

namespace TestApi.Abstractions;

/// <summary>
///     Базовый класс для инициализации данных
/// </summary>
/// <typeparam name="TContext">Тип контекста базы данных</typeparam>
public abstract class DataSeederBase<TContext> : IDataSeeder where TContext : DbContext
{
    protected readonly TContext Context;

    protected DataSeederBase(TContext context)
    {
        Context = context;
    }

    /// <summary>
    ///     Инициализация данных в базе данных
    /// </summary>
    public abstract Task SeedAsync();
}