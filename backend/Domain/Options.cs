namespace GectorSale.Api.Domain;

public sealed class DemoOptions
{
    /// <summary>
    /// Публичный доступ к демо-заявкам без токена (требование ТЗ: демо открывается по прямой ссылке).
    /// Для реальных заявок доступ всегда проверяется по AccessToken.
    /// </summary>
    public bool PublicAccess { get; set; } = true;
}

public sealed class StaffOptions
{
    public string Token { get; set; } = string.Empty;
}
