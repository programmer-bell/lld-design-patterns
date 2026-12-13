var calculator = new DiscountCalculator();

Console.WriteLine("Discount calculation - fixed policy selection");
Console.WriteLine($"Regular: {calculator.Calculate(100m, "regular"):C}");
Console.WriteLine($"Member:  {calculator.Calculate(100m, "member"):C}");
Console.WriteLine($"Seasonal:{calculator.Calculate(100m, "seasonal"):C}");

// CHANGE REQUEST:
// Add a campaign discount and allow sales to combine seasonal and member rules.
// The current switch in Calculate must be edited for every policy and combination.
// A missed branch or wrong case can charge the wrong amount, and testing one policy
// requires constructing the whole calculator rather than the policy alone.

sealed class DiscountCalculator
{
    public decimal Calculate(decimal subtotal, string policy)
    {
        return policy.ToLowerInvariant() switch
        {
            "regular" => subtotal,
            "member" => subtotal * 0.90m,
            "seasonal" => subtotal * 0.85m,
            _ => throw new ArgumentException($"Unknown discount policy: {policy}")
        };
    }
}
