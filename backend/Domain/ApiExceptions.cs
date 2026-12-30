namespace GectorSale.Api.Domain;

/// <summary>Ошибка предметной области/API, превращается в ProblemDetails в Program.cs.</summary>
public sealed class ApiException(int statusCode, string title, string detail) : Exception(detail)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
    public string Detail { get; } = detail;

    public static ApiException NotFound(string title, string detail) =>
        new(StatusCodes.Status404NotFound, title, detail);

    public static ApiException Forbidden(string title, string detail) =>
        new(StatusCodes.Status403Forbidden, title, detail);

    public static ApiException Conflict(string title, string detail) =>
        new(StatusCodes.Status409Conflict, title, detail);

    public static ApiException Unauthorized(string title, string detail) =>
        new(StatusCodes.Status401Unauthorized, title, detail);
}
