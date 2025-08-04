using System.Collections;
using Humanizer;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using TestApi.Abstractions.Common;
using TestApi.Entities.Base;
using TestApi.Models.Common;
using SortOrder = TestApi.Common.Enums.SortOrder;

namespace TestApi.Extensions;

/// <summary>
/// </summary>
public static class EnumerableExtensions
{
    /// <summary>
    ///     Представление <see cref="IEnumerable{T}" /> в <see cref="CollectionResult{T}" />
    /// </summary>
    /// <param name="source">Коллекция</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <typeparam name="T">Тип элементов коллекции</typeparam>
    /// <returns>Коллекция, обёрнутая в <see cref="CollectionResult{T}" /></returns>
    public static async Task<CollectionResult<T>> ToCollectionResultAsync<T>(
        this IEnumerable<T> source,
        CancellationToken cancellationToken = default)
    {
        return await source.ToCollectionResultAsync(null, cancellationToken);
    }

    /// <summary>
    ///     Представление <see cref="IEnumerable{T}" /> в <see cref="CollectionResult{T}" />
    /// </summary>
    /// <param name="source">Коллекция</param>
    /// <param name="pageContext">Контекст для постраничного вывода</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <typeparam name="T">Тип элементов коллекции</typeparam>
    /// <returns>Коллекция, обёрнутая в <see cref="CollectionResult{T}" /></returns>
    public static async Task<CollectionResult<T>> ToCollectionResultAsync<T>(
        this IEnumerable<T> source,
        IPageContext? pageContext,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await Task.Run(() => source.Count(), cancellationToken);

        if (!string.IsNullOrEmpty(pageContext?.SortBy))
        {
            source = pageContext.SortOrder == SortOrder.Ascending
                ? source.OrderBy(e => GetPropertyValue(e, pageContext.SortBy))
                : source.OrderByDescending(e => GetPropertyValue(e, pageContext.SortBy));
        }

        if (pageContext?.Offset.HasValue == true)
        {
            source = source.Skip(pageContext.Offset.Value);
        }

        if (pageContext?.Limit.HasValue == true)
        {
            source = source.Take(pageContext.Limit.Value);
        }

        var data = await Task.Run(() => source.ToList(), cancellationToken);

        return new CollectionResult<T>(data, totalCount);
    }

    /// <summary>
    ///     Проверяет, является ли содержимое частичного набора подмножеством содержимого полного набора
    /// </summary>
    /// <typeparam name="T">Тип элементов коллекций. Должен поддерживать сравнение на равенство</typeparam>
    /// <param name="partial">Частичный набор элементов</param>
    /// <param name="full">Полный набор элементов</param>
    /// <returns>
    ///     Значение true, если перечисление partial является подмножеством full;
    ///     в противном случае — значение false.
    /// </returns>
    public static bool IsSubsetOf<T>(this IEnumerable<T> partial, IEnumerable<T> full)
    {
        if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(IDictionary))
        {
            throw new InvalidOperationException("Этот метод не поддерживает словари.");
        }

        ArgumentNullException.ThrowIfNull(partial);
        ArgumentNullException.ThrowIfNull(full);

        var fullSet = new HashSet<T>(full);
        return partial.All(item => fullSet.Contains(item));
    }

    /// <summary>
    ///     Проверяет, имеют ли две коллекции одинаковое содержимое в соответствии с указанной функцией селектора
    ///     ключей, учитывая дубликаты
    /// </summary>
    /// <param name="first">Первая коллекция</param>
    /// <param name="second">Вторая коллекция</param>
    /// <param name="selector">Функция, извлекающая ключ для каждого элемента</param>
    /// <typeparam name="TEntity">Тип элементов коллекций</typeparam>
    /// <typeparam name="TKey">Тип ключа элементов коллекций</typeparam>
    /// <returns>Значение true, если коллекции имеют одинаковое содержимое; в противном случае — значение false</returns>
    public static bool EqualsBy<TEntity, TKey>(
        this IEnumerable<TEntity> first,
        IEnumerable<TEntity> second,
        Func<TEntity, TKey> selector)
        where TEntity : Entity<TKey>
        where TKey : notnull
    {
        var dictionary1 = first.GroupBy(selector)
            .ToDictionary(g => g.Key, g => g.Count());
        var dictionary2 = second.GroupBy(selector)
            .ToDictionary(g => g.Key, g => g.Count());

        return dictionary1.Count == dictionary2.Count &&
               dictionary1.All(item => dictionary2.TryGetValue(item.Key, out var count) && count == item.Value);
    }

    private static object GetPropertyValue<T>(T item, string propertyName)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (propertyName == null)
        {
            throw new ArgumentNullException(nameof(propertyName));
        }

        var propertyInfo = typeof(T).GetProperty(propertyName.Dehumanize());
        if (propertyInfo == null)
        {
            throw new ArgumentException($"Property {propertyName} not found on type {typeof(T).FullName}");
        }

        return propertyInfo.GetValue(item, null)!;
    }
}