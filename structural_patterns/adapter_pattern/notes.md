# Adapter Pattern

## 1. The problem: a concrete story

A checkout service uses application terms such as dollars, charge, refund, and payment result.
A third-party gateway exposes cents, `MakeCharge`, `MakeRefund`, and a gateway-specific result
record. Checkout needs to use that gateway without leaking every SDK detail into its own code.

## 2. Why the naive solution fails

In [without_adapter_pattern/main.cs](./without_adapter_pattern/main.cs), checkout converts
dollars to cents and translates gateway result fields itself. Switching gateways requires
changing those conversions and tests in the checkout class. Multiple payment providers would
make its payment and refund methods grow into provider branches.

## 3. How the pattern solves it

The **Adapter** pattern converts one interface into an interface expected by an application.
The client calls the adapter's application interface, while the adapter translates calls to the
third-party object or inherited API.

```mermaid
classDiagram
    class IPaymentGateway {
        <<interface>>
        +Charge(decimal, string) PaymentResult
        +Refund(string, decimal) bool
    }
    class Checkout {
        +Pay(decimal, string)
        +Refund(string, decimal)
    }
    class ThirdPartyPaymentGateway {
        +MakeCharge(long, string) GatewayChargeResult
        +MakeRefund(string, long) bool
    }
    class ThirdPartyGatewayObjectAdapter
    class ThirdPartyGatewayClassAdapter

    Checkout --> IPaymentGateway
    IPaymentGateway <|.. ThirdPartyGatewayObjectAdapter
    IPaymentGateway <|.. ThirdPartyGatewayClassAdapter
    ThirdPartyGatewayObjectAdapter --> ThirdPartyPaymentGateway
    ThirdPartyPaymentGateway <|-- ThirdPartyGatewayClassAdapter
```

## 4. Walkthrough of the with code

[with_adapter_pattern/main.cs](./with_adapter_pattern/main.cs) declares `IPaymentGateway`.
Checkout accepts that interface and never names the third-party gateway.

The object adapter stores `ThirdPartyPaymentGateway` and translates each call through
composition. The class adapter inherits the third-party class and implements the application
interface, so it exposes inherited gateway methods and application methods on one object.

## 5. Variants

### Object Adapter

- **Problem solved:** Adapts a gateway through composition and can hold more than one
  implementation.
- **Cost:** It stores another object and delegates calls through wrapper methods.
- **Choose it:** The SDK is a third-party class or should remain replaceable; composition is
  preferred.

### Class Adapter

- **Problem solved:** Adapts by inheritance and direct access to inherited members.
- **Cost:** C# inheritance is unavailable to sealed third-party classes and couples the adapter
  to one base type.
- **Choose it:** The SDK class is inheritable and the direct inheritance relationship is useful
  or required for teaching the pattern.

## 6. New problems this solution introduces

Adapters add translation code and can hide unsupported third-party behavior. Conversions such
as decimal dollars to long cents can lose precision or round differently. An adapter can become
a large wrapper if its interface grows, and it may need tests for mapping null, status codes,
timeouts, and SDK exceptions.

## 7. When to use it

Use Adapter to integrate a legacy or third-party API behind an interface the application already
owns. It is useful when provider replacement is possible but provider APIs differ.

## 8. When NOT to use it, and the simpler alternative

Do not use Adapter if application code already uses the provider API directly and provider
coupling is intentional. Use a small helper for one isolated conversion if no interface
abstraction is needed. Avoid wrapping every method of a stable SDK with no reuse or test benefit.

## 9. How to decide

1. Does an existing class expose compatible behavior under a different interface?
2. If no, use a direct implementation or a factory.
3. Can composition hold the third-party object? Prefer the object adapter.
4. Is inheritance and direct access possible and deliberately useful? The class adapter can fit.

## 10. Commonly confused with

Adapter differs from **Decorator**: Adapter changes or maps an interface, while Decorator
preserves an interface and adds behavior. It differs from **Facade**: Adapter translates one
provider, while Facade provides a simpler entry point across a subsystem. It differs from
**Bridge**: Adapter resolves incompatible existing APIs, while Bridge separates two abstractions
designed to vary together.

## 11. Real examples in .NET

You can find Adapter-style layers in .NET:

- `System.Web.Http.HttpContext` compatibility layers and legacy interop wrappers translate old
  APIs behind modern abstractions.
- Logging providers adapt provider-specific logging APIs to `Microsoft.Extensions.Logging.ILogger`.
- Stream adapters and text reader/writer adapters translate one I/O shape into another while
  preserving application-level operations.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/adapter_pattern/without_adapter_pattern/main.cs
dotnet run --file structural_patterns/adapter_pattern/with_adapter_pattern/main.cs
```

Both programs charge 59.95 USD and refund 12.50 from a transaction. The with_ program shows
object and class adapters.

## 13. Practice exercise

Add a mock alternate gateway with a `PayInCents` API and `RefundByReference` status enum.
Implement both an object adapter and a class adapter if inheritance is available. Then test
that Checkout has no provider-specific names.

## Interview questions

**What problem does Adapter solve?**

It translates an existing provider interface into the interface expected by the client.

**Why prefer the object adapter?**

Composition avoids base-class restrictions, makes provider replacement easier, and normally
provides a more flexible adapter lifetime.

**What is the main risk of an adapter?**

It can hide or lose provider semantics during conversion, especially when codes, rounding, or
error types do not map one-to-one.
