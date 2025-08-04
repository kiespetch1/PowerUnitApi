using System.Net;
using TestApi.Exceptions.Base;

namespace TestApi.Exceptions;

/// <summary>
///     Исключение при валидации данных объекта
/// </summary>
public class ValidationException : RequestException
{
    /// <summary />
    public ValidationException(IEnumerable<System.IO.InvalidDataException> exceptions) : base(HttpStatusCode.BadRequest,
        exceptions)
    {
    }
}