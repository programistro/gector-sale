using GectorSale.Api.Data;

namespace GectorSale.Api.Domain;

public static class OrderSteps
{
    public const string Received = "received";
    public const string Matching = "matching";
    public const string Offer = "offer";
    public const string Shipment = "shipment";
    public const string Shipped = "shipped";
}

public static class PaymentStates
{
    public const string NotIssued = "not_issued";
    public const string Unpaid = "unpaid";
    public const string Paid = "paid";
}

public static class ItemStatuses
{
    public const string Pending = "pending";
    public const string Matched = "matched";
}

public static class BuyerActions
{
    public const string None = "none";
    public const string Confirm = "confirm";
    public const string Pay = "pay";
}

public static class InvoiceScopes
{
    public const string Partial = "partial";
    public const string Full = "full";
}

/// <summary>
/// Демо-ключи (они же publicId демо-заказов). Порядок используется на витрине и при сбросе демо.
/// </summary>
public static class DemoScenarioKeys
{
    public static readonly string[] All =
    [
        OrderSteps.Received,
        OrderSteps.Matching,
        OrderSteps.Offer,
        "confirmed",
        OrderSteps.Shipment,
        OrderSteps.Shipped,
    ];

    public const string Default = OrderSteps.Matching;
}

public static class OrderStateMachine
{
    public static readonly string[] StepOrder =
    [
        OrderSteps.Received,
        OrderSteps.Matching,
        OrderSteps.Offer,
        OrderSteps.Shipment,
        OrderSteps.Shipped,
    ];

    /// <summary>
    /// Сценарий для интерфейса: подтверждённое, но неоплаченное предложение — отдельный экран "confirmed".
    /// </summary>
    public static string ScenarioId(OrderEntity order)
    {
        if (order.Step == OrderSteps.Offer && order.Confirmed &&
            order.PaymentStatus != PaymentStates.Paid)
        {
            return "confirmed";
        }

        return order.Step;
    }

    public static string BuyerAction(OrderEntity order)
    {
        if (order.Step == OrderSteps.Offer && !order.Confirmed)
        {
            return BuyerActions.Confirm;
        }

        if (order.Step == OrderSteps.Offer && order.Confirmed &&
            order.PaymentStatus != PaymentStates.Paid)
        {
            return BuyerActions.Pay;
        }

        return BuyerActions.None;
    }

    public static bool CanConfirm(OrderEntity order) =>
        order.Step == OrderSteps.Offer && !order.Confirmed;

    public static bool CanPay(OrderEntity order) =>
        order.Step == OrderSteps.Offer && order.Confirmed &&
        order.PaymentStatus != PaymentStates.Paid;
}
