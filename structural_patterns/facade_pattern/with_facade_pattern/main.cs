Console.WriteLine("1. Single Facade");
var checkoutFacade = new CheckoutFacade();
var order = new Order("Ada", "ada@example.com", "USB-C cable", 24.90m);
var result = checkoutFacade.PlaceOrder(order);
Console.WriteLine(result);

Console.WriteLine();
Console.WriteLine("2. Layered Facades");
var commerce = new CommerceFacade();
var layeredResult = commerce.CompleteCheckout(order);
Console.WriteLine(layeredResult);

// CHANGE REQUEST HANDLING:
// The caller uses PlaceOrder or CompleteCheckout once. The facade owns validation,
// compensation, subsystem order, and confirmation. Callers do not know the internal
// inventory/payment/shipping APIs or the sequence in which they execute.

sealed record Order(
    string CustomerName,
    string Email,
    string Item,
    decimal Amount);

sealed record CheckoutResult(bool Success, string Message);

sealed class InventoryService
{
    public bool Reserve(Order order)
    {
        Console.WriteLine($"Inventory reserved: {order.Item}");
        return true;
    }

    public void Release(Order order)
    {
        Console.WriteLine($"Inventory released: {order.Item}");
    }
}

sealed class PaymentService
{
    public bool Charge(Order order)
    {
        Console.WriteLine($"Payment charged: {order.Amount:C}");
        return true;
    }
}

sealed class ShippingService
{
    public string CreateShipment(Order order)
    {
        Console.WriteLine($"Shipment created for: {order.CustomerName}");
        return $"SHIP-{order.Item.Length:D4}";
    }
}

sealed class NotificationService
{
    public void SendConfirmation(Order order, string shipment)
    {
        Console.WriteLine($"Confirmation sent to: {order.Email}, shipment {shipment}");
    }
}

// --- Single Facade ---
// One public operation coordinates all required subsystems behind a stable use case.
sealed class CheckoutFacade
{
    private readonly InventoryService _inventory = new();
    private readonly PaymentService _payment = new();
    private readonly ShippingService _shipping = new();
    private readonly NotificationService _notifications = new();

    public CheckoutResult PlaceOrder(Order order)
    {
        if (!_inventory.Reserve(order))
        {
            return new CheckoutResult(false, "Checkout failed: item unavailable");
        }

        if (!_payment.Charge(order))
        {
            _inventory.Release(order);
            return new CheckoutResult(false, "Checkout failed: payment declined");
        }

        var shipment = _shipping.CreateShipment(order);
        _notifications.SendConfirmation(order, shipment);
        return new CheckoutResult(
            true,
            $"Order placed: {order.Item}, shipment {shipment}");
    }
}

// --- Layered Facades ---
// Smaller domain facades hide separate workflows, while a commerce facade composes them.
sealed class FulfillmentFacade
{
    private readonly ShippingService _shipping = new();

    public string Dispatch(Order order)
    {
        return _shipping.CreateShipment(order);
    }
}

sealed class CustomerCommunicationFacade
{
    private readonly NotificationService _notifications = new();

    public void Confirm(Order order, string shipment)
    {
        _notifications.SendConfirmation(order, shipment);
    }
}

sealed class CommerceFacade
{
    private readonly InventoryService _inventory = new();
    private readonly PaymentService _payment = new();
    private readonly FulfillmentFacade _fulfillment = new();
    private readonly CustomerCommunicationFacade _communication = new();

    public CheckoutResult CompleteCheckout(Order order)
    {
        if (!_inventory.Reserve(order))
        {
            return new CheckoutResult(false, "Checkout failed: item unavailable");
        }

        if (!_payment.Charge(order))
        {
            _inventory.Release(order);
            return new CheckoutResult(false, "Checkout failed: payment declined");
        }

        var shipment = _fulfillment.Dispatch(order);
        _communication.Confirm(order, shipment);
        return new CheckoutResult(
            true,
            $"Order placed: {order.Item}, shipment {shipment}");
    }
}
