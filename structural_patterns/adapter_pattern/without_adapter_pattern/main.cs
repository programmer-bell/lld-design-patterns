var checkout = new Checkout();

Console.WriteLine("Checkout - direct third-party gateway dependency");
checkout.Pay(59.95m, "USD");
checkout.Refund("pay-1001", 12.50m);

// CHANGE REQUEST:
// Switch to another payment gateway whose API uses cents and different result names.
// Checkout must edit every call and translate between dollars and cents, gateway
// exceptions and status codes. Another gateway branch will add more conversions,
// so checkout becomes coupled to external SDK details and harder to test.

sealed class Checkout
{
    private readonly ThirdPartyPaymentGateway _gateway = new();

    public void Pay(decimal dollars, string currency)
    {
        var cents = (long)(dollars * 100);
        var gatewayResult = _gateway.MakeCharge(cents, currency.ToUpperInvariant());

        Console.WriteLine(
            gatewayResult.Success
                ? $"Payment approved: {gatewayResult.TransactionId}"
                : $"Payment rejected: {gatewayResult.ErrorCode}");
    }

    public void Refund(string transactionId, decimal dollars)
    {
        var cents = (long)(dollars * 100);
        var success = _gateway.MakeRefund(transactionId, cents);

        Console.WriteLine(success
            ? $"Refund approved: {transactionId}"
            : $"Refund rejected: {transactionId}");
    }
}

sealed class ThirdPartyPaymentGateway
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
