namespace TestApi.Entities.Base;

/// <summary>
///     Базовый класс для всех сущностей
/// </summary>
/// <typeparam name="TKey">Тип ключа</typeparam>
public abstract class Entity<TKey>
{
    /// <summary>
    ///     Ключ
    /// </summary>
    public TKey Id { get; set; }
}