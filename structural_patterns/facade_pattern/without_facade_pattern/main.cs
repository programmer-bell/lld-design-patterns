Console.WriteLine("Order checkout - direct subsystem coordination");

var order = new Order("Ada", "ada@example.com", "USB-C cable", 24.90m);
var inventory = new InventoryService();
var payment = new PaymentService();
var shipping = new ShippingService();
var notifications = new NotificationService();

if (!inventory.Reserve(order))
{
    Console.WriteLine("Checkout failed: item unavailable");
    return;
}

if (!payment.Charge(order))
{
    inventory.Release(order);
    Console.WriteLine("Checkout failed: payment declined");
    return;
}

var shipment = shipping.CreateShipment(order);
notifications.SendConfirmation(order, shipment);
Console.WriteLine($"Order placed: {order.Item}, shipment {shipment}");

// CHANGE REQUEST:
// Centralize a standard checkout and expose a single PlaceOrder operation.
// The caller currently repeats reserve/charge/shipping/confirmation logic and must
// know compensation rules such as releasing inventory after payment failure.
// Every future caller can execute the steps in a different order or omit one,
// creating inconsistent checkout behavior.

sealed record Order(
    string CustomerName,
    string Email,
    string Item,
    decimal Amount);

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
