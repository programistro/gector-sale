using GectorSale.Api.Contracts;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using GectorSale.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GectorSale.Api.Controllers;

[ApiController]
[Route("api/demo")]
[Produces("application/json")]
public sealed class DemoController(
    AppDbContext db,
    OrderWorkflowService workflow,
    StaffAuthService staffAuth,
    IOptions<DemoOptions> demoOptions) : ControllerBase
{
    private readonly DemoOptions _demo = demoOptions.Value;

    /// <summary>Список шести демо-сценариев с их актуальным состоянием (для витрины).</summary>
    [HttpGet("scenarios")]
    [ProducesResponseType(typeof(List<DemoScenarioSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DemoScenarioSummaryDto>>> Scenarios(CancellationToken ct) =>
        Ok(await workflow.GetDemoSummariesAsync(ct));

    /// <summary>Сброс демо-заказов к исходным шести состояниям. Публичен при Demo:PublicAccess=true.</summary>
    [HttpPost("reset")]
    [ProducesResponseType(typeof(List<DemoScenarioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<DemoScenarioSummaryDto>>> Reset(CancellationToken ct)
    {
        if (!_demo.PublicAccess && !staffAuth.IsAuthorized(Request))
        {
            throw ApiException.Forbidden(
                "Demo reset is disabled",
                "Public demo access is disabled; provide X-Staff-Token to reset demo orders.");
        }

        await DemoSeeder.ResetAsync(db, ct);
        return Ok(await workflow.GetDemoSummariesAsync(ct));
    }
}
