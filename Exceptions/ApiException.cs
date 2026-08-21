namespace CalorieCounter.Api.Exceptions;

/// <summary>
/// استثنای API با همان قالب خطای NestJS:
/// { statusCode, message, error }
/// </summary>
public class ApiException : Exception
{
    public int StatusCode { get; }

    public string Error { get; }

    public ApiException(int statusCode, string message, string error)
        : base(message)
    {
        StatusCode = statusCode;
        Error = error;
    }
}
