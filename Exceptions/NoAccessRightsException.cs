using System.Net;
using TestApi.Exceptions.Base;

namespace TestApi.Exceptions;

/// <summary>
///     Исключение "Нет прав доступа"
/// </summary>
public class NoAccessRightsException : RequestException
{
    /// <summary />
    public NoAccessRightsException() : base(HttpStatusCode.Forbidden, "Нет прав доступа") { }

    /// <summary />
    public NoAccessRightsException(string message) : base(HttpStatusCode.Forbidden, message) { }
}