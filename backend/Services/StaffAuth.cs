using GectorSale.Api.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace GectorSale.Api.Services;

public sealed class StaffAuthService(IOptions<StaffOptions> staffOptions)
{
    private readonly StaffOptions _staff = staffOptions.Value;

    public bool IsAuthorized(HttpRequest request)
    {
        if (string.IsNullOrWhiteSpace(_staff.Token))
        {
            return false;
        }

        var provided = request.Headers["X-Staff-Token"].FirstOrDefault();
        return OrderAccessService.TokensEqual(provided, _staff.Token);
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class StaffAuthorizeAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var auth = context.HttpContext.RequestServices.GetRequiredService<StaffAuthService>();
        if (!auth.IsAuthorized(context.HttpContext.Request))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = "Missing or invalid X-Staff-Token header.",
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized,
                ContentTypes = { "application/problem+json" },
            };
            return;
        }

        await next();
    }
}
