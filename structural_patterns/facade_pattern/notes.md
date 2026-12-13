# Facade Pattern

## 1. The problem: a concrete story

An e-commerce checkout must reserve inventory, charge payment, create shipment, and send a
customer confirmation. Callers should place an order without knowing those subsystem APIs or
their compensation sequence.

## 2. Why the naive solution fails

In [without_facade_pattern/main.cs](./without_facade_pattern/main.cs), checkout logic is in
top-level application code. The caller knows four subsystem classes and must reserve inventory,
charge payment, release inventory on failure, dispatch shipping, and notify the customer in the
right sequence. Repeating this flow creates inconsistent error handling.

## 3. How the pattern solves it

The **Facade** pattern gives a subsystem or use case a smaller public entry point. The facade
coordinates lower-level objects, while callers depend on one operation instead of the whole
subsystem graph.

```mermaid
classDiagram
    class CheckoutFacade {
        +PlaceOrder(Order) CheckoutResult
    }
    class CommerceFacade {
        +CompleteCheckout(Order) CheckoutResult
    }
    class InventoryService
    class PaymentService
    class ShippingService
    class NotificationService
    class FulfillmentFacade
    class CustomerCommunicationFacade

    CheckoutFacade --> InventoryService
    CheckoutFacade --> PaymentService
    CheckoutFacade --> ShippingService
    CheckoutFacade --> NotificationService
    CommerceFacade --> InventoryService
    CommerceFacade --> PaymentService
    CommerceFacade --> FulfillmentFacade
    CommerceFacade --> CustomerCommunicationFacade
    FulfillmentFacade --> ShippingService
    CustomerCommunicationFacade --> NotificationService
```

## 4. Walkthrough of the with code

[with_facade_pattern/main.cs](./with_facade_pattern/main.cs) shows both variants.
`CheckoutFacade` exposes `PlaceOrder` and owns the complete sequence. `CommerceFacade` demonstrates
layering: fulfillment and communication are smaller facades over shipping and notification, while
commerce coordinates inventory and payment with those domain facades.

Both variants return `CheckoutResult`, so callers receive success or failure without interpreting
four subsystem outputs.

## 5. Variants

### Single Facade

- **Problem solved:** Provides one operation for a complete use case and hides subsystem details.
- **Cost:** A broad facade can grow as it collects unrelated operations.
- **Choose it:** One application workflow repeatedly coordinates the same subsystem group.

### Layered Facades

- **Problem solved:** Splits the subsystem into domain-sized facades that a higher facade
  composes.
- **Cost:** It adds layers and delegation paths.
- **Choose it:** A large domain has stable areas that can own simpler public workflows.

## 6. New problems this solution introduces

A facade can become an oversized service with too many responsibilities. It may hide errors or
lock callers away from lower-level APIs that need control. It also adds delegation, and a broad
method may duplicate business logic if not kept synchronized with internal components.

## 7. When to use it

Use Facade for a repeated use case that crosses multiple subsystem APIs and should present one
stable operation to callers. It also helps move orchestration out of UI, API, or worker code.

## 8. When NOT to use it, and the simpler alternative

Do not add Facade if there is only one subsystem or callers genuinely need low-level control.
Use direct calls or an application service with two or three classes. Do not create a facade
that mirrors every internal method one-for-one; that wrapper provides little abstraction.

## 9. How to decide

1. Does one caller have to coordinate several unrelated subsystem APIs?
2. If no, keep direct composition.
3. Is there a stable use case that should be the public operation? Add a single facade.
4. Is the domain too large for one class? Split domain facades, then compose them.

## 10. Commonly confused with

Facade differs from **Adapter**: Adapter translates one incompatible interface, while Facade
offers a simpler view of a subsystem. It differs from **Mediator**: Facade mainly simplifies
outward access, while Mediator controls how colleagues communicate. It differs from **Command**:
Facade exposes a workflow, while Command encapsulates one request and can be queued or undone.

## 11. Real examples in .NET

You can find Facade-style APIs in .NET:

- `System.IO.File` exposes high-level file operations over lower-level stream and OS services.
- `HttpClient` offers a simpler request API over connection, handler, and protocol components.
- ASP.NET Core `WebApplication` is a composition surface that hides or simplifies framework setup.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/facade_pattern/without_facade_pattern/main.cs
dotnet run --file structural_patterns/facade_pattern/with_facade_pattern/main.cs
```

Both programs checkout a USB-C cable for 24.90. The with_ program shows a single facade and
layered domain facades.

## 13. Practice exercise

Make payment decline in one test and inventory reserve fail in another. Verify the facade
releases inventory after a decline and does not create shipment or confirmation after failure.

## Interview questions

**What does Facade hide?**

It hides subsystem classes and their coordination sequence behind a smaller public API.

**Does Facade add behavior?**

It can own orchestration and compensation, but its core purpose is simplifying access rather
than changing subsystem behavior.

**Why might a Facade become a bad design?**

It can grow into a broad god object or hide needed low-level control, making the subsystem
harder to test and evolve.
