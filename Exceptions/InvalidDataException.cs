using System.Net;
using TestApi.Exceptions.Base;

namespace TestApi.Exceptions;

/// <summary>
///     Исключение "Неверные данные"
/// </summary>
public class InvalidDataException : RequestException
{
    /// <summary />
    public InvalidDataException() : base(HttpStatusCode.BadRequest, "Введенные данные некорректны") { }

    /// <summary />
    public InvalidDataException(string message) : base(HttpStatusCode.BadRequest, message) { }
}