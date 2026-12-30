using System.Security.Cryptography;
using System.Text;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using Microsoft.Extensions.Options;

namespace GectorSale.Api.Services;

public sealed class OrderAccessService(IOptions<DemoOptions> demoOptions)
{
    private readonly DemoOptions _demo = demoOptions.Value;

    public bool HasAccess(OrderEntity order, HttpRequest request)
    {
        if (order.IsDemo && _demo.PublicAccess)
        {
            return true;
        }

        var provided = request.Headers["X-Order-Token"].FirstOrDefault()
                       ?? request.Query["token"].FirstOrDefault();

        return TokensEqual(provided, order.AccessToken);
    }

    public static bool TokensEqual(string? provided, string expected)
    {
        if (string.IsNullOrEmpty(provided) || string.IsNullOrEmpty(expected))
        {
            return false;
        }

        var providedBytes = Encoding.UTF8.GetBytes(provided.Trim());
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        return providedBytes.Length == expectedBytes.Length &&
               CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes);
    }
}
