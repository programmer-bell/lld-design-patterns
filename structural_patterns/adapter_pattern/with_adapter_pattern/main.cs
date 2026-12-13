Console.WriteLine("1. Object Adapter");
IPaymentGateway objectGateway = new ThirdPartyGatewayObjectAdapter(new ThirdPartyPaymentGateway());
RunCheckout(objectGateway);

Console.WriteLine();
Console.WriteLine("2. Class Adapter");
IPaymentGateway classGateway = new ThirdPartyGatewayClassAdapter();
RunCheckout(classGateway);

static void RunCheckout(IPaymentGateway gateway)
{
    var checkout = new Checkout(gateway);
    checkout.Pay(59.95m, "USD");
    checkout.Refund("pay-1001", 12.50m);
}

// CHANGE REQUEST HANDLING:
// Checkout depends only on IPaymentGateway. A new gateway needs an adapter that
// translates dollars and application result types to its SDK. Existing checkout
// code and refund logic remain unchanged.

sealed record PaymentResult(bool Succeeded, string? TransactionId, string? ErrorCode);

interface IPaymentGateway
{
    PaymentResult Charge(decimal dollars, string currency);
    bool Refund(string transactionId, decimal dollars);
}

sealed class Checkout
{
    private readonly IPaymentGateway _gateway;

    public Checkout(IPaymentGateway gateway)
    {
        _gateway = gateway;
    }

    public void Pay(decimal dollars, string currency)
    {
        var result = _gateway.Charge(dollars, currency);
        Console.WriteLine(result.Succeeded
            ? $"Payment approved: {result.TransactionId}"
            : $"Payment rejected: {result.ErrorCode}");
    }

    public void Refund(string transactionId, decimal dollars)
    {
        var approved = _gateway.Refund(transactionId, dollars);
        Console.WriteLine(approved
            ? $"Refund approved: {transactionId}"
            : $"Refund rejected: {transactionId}");
    }
}

class ThirdPartyPaymentGateway
{
    public GatewayChargeResult MakeCharge(long cents, string currency)
    {
        return cents > 0
            ? new GatewayChargeResult(true, $"pay-{1000 + cents % 10}", null)
            : new GatewayChargeResult(false, null, "INVALID_AMOUNT");
    }

    public bool MakeRefund(string transactionId, long cents)
    {
        return cents > 0 && transactionId.StartsWith("pay-", StringComparison.Ordinal);
    }
}

sealed record GatewayChargeResult(
    bool Success,
    string? TransactionId,
    string? ErrorCode);

// --- Object Adapter ---
// Composition holds the third-party object and exposes the application interface.
sealed class ThirdPartyGatewayObjectAdapter : IPaymentGateway
{
    private readonly ThirdPartyPaymentGateway _gateway;

    public ThirdPartyGatewayObjectAdapter(ThirdPartyPaymentGateway gateway)
    {
        _gateway = gateway;
    }

    public PaymentResult Charge(decimal dollars, string currency)
    {
        var cents = Convert.ToInt64(dollars * 100);
        var result = _gateway.MakeCharge(cents, currency.ToUpperInvariant());

        return new PaymentResult(
            result.Success,
            result.TransactionId,
            result.ErrorCode);
    }

    public bool Refund(string transactionId, decimal dollars)
    {
        var cents = Convert.ToInt64(dollars * 100);
        return _gateway.MakeRefund(transactionId, cents);
    }
}

// --- Class Adapter ---
// Inheritance exposes third-party methods through an application interface.
sealed class ThirdPartyGatewayClassAdapter : ThirdPartyPaymentGateway, IPaymentGateway
{
    public PaymentResult Charge(decimal dollars, string currency)
    {
        var cents = Convert.ToInt64(dollars * 100);
        var result = MakeCharge(cents, currency.ToUpperInvariant());

        return new PaymentResult(
            result.Success,
            result.TransactionId,
            result.ErrorCode);
    }

    public bool Refund(string transactionId, decimal dollars)
    {
        var cents = Convert.ToInt64(dollars * 100);
        return MakeRefund(transactionId, cents);
    }
}
