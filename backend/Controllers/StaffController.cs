using GectorSale.Api.Contracts;
using GectorSale.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GectorSale.Api.Controllers;

/// <summary>Служебные операции персонала. Доступ по заголовку X-Staff-Token.</summary>
[ApiController]
[Route("api/staff/orders/{publicId}")]
[Produces("application/json")]
[StaffAuthorize]
public sealed class StaffController(OrderWorkflowService workflow) : ControllerBase
{
    /// <summary>Взять заявку в подбор: received → matching.</summary>
    [HttpPost("matching/start")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> StartMatching(string publicId, CancellationToken ct) =>
        Ok(await workflow.StartMatchingAsync(publicId, ct));

    /// <summary>Подобрать позицию: указать товар поставщика, цену и срок.</summary>
    [HttpPut("items/{lineNo:int}/match")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> MatchItem(
        string publicId, int lineNo, [FromBody] MatchItemRequest request, CancellationToken ct) =>
        Ok(await workflow.MatchItemAsync(publicId, lineNo, request, ct));

    /// <summary>Опубликовать оферту и выставить счёт: matching → offer (все позиции должны быть подобраны).</summary>
    [HttpPost("offer/publish")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> PublishOffer(string publicId, CancellationToken ct) =>
        Ok(await workflow.PublishOfferAsync(publicId, ct));

    /// <summary>Передать оплаченную заявку в отгрузку.</summary>
    [HttpPost("shipment")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> HandToShipment(string publicId, CancellationToken ct) =>
        Ok(await workflow.HandToShipmentAsync(publicId, ct));

    /// <summary>Отметить заявку отгруженной: shipment → shipped.</summary>
    [HttpPost("ship")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> Ship(string publicId, CancellationToken ct) =>
        Ok(await workflow.ShipAsync(publicId, ct));
}
