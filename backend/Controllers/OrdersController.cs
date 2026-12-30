using GectorSale.Api.Contracts;
using GectorSale.Api.Domain;
using GectorSale.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GectorSale.Api.Controllers;

[ApiController]
[Route("api/orders/{publicId}")]
[Produces("application/json")]
public sealed class OrdersController(
    OrderWorkflowService workflow,
    InvoicePdfService pdfService) : ControllerBase
{
    /// <summary>Текущее состояние заявки для кабинета покупателя.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderViewDto>> Get(string publicId, CancellationToken ct) =>
        Ok(await workflow.GetOrderViewAsync(publicId, Request, ct));

    /// <summary>Подтверждение оферты покупателем. Переход offer → confirmed, идемпотентно.</summary>
    [HttpPost("confirm")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> Confirm(
        string publicId,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct) =>
        Ok(await workflow.ConfirmAsync(publicId, idempotencyKey, Request, ct));

    /// <summary>Учебная оплата подтверждённой оферты. Переход confirmed → shipment (оплачено).</summary>
    [HttpPost("pay")]
    [ProducesResponseType(typeof(OrderViewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderViewDto>> Pay(
        string publicId,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct) =>
        Ok(await workflow.PayAsync(publicId, idempotencyKey, Request, ct));

    /// <summary>PDF-счёт формируется на лету из снимка выставленного счёта (без хранения файлов).</summary>
    [HttpGet("invoice")]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Invoice(string publicId, CancellationToken ct)
    {
        var order = await workflow.LoadOrderAsync(publicId, ct, tracking: false);
        workflow.EnsureAccess(order, Request);

        var invoice = OrderViewMapper.ActiveInvoice(order)
                      ?? throw ApiException.Conflict(
                          "Invoice not issued",
                          "This order has no active invoice yet.");

        var bytes = pdfService.Generate(order, invoice);
        Response.Headers.ContentDisposition =
            $"attachment; filename=\"{OrderViewMapper.DownloadName(invoice)}\"";

        return File(bytes, "application/pdf");
    }
}
