# Decorator Pattern

## 1. The problem: a concrete story

A coffee shop lets customers start with an espresso or latte and add milk, caramel, whipped
cream, or a discount. The system must calculate a description and price for every selected
combination without creating a class for every possible combination.

## 2. Why the naive solution fails

In [without_decorator_pattern/main.cs](./without_decorator_pattern/main.cs), extras are strings
and prices live in a switch. Adding whipped cream requires extending the switch. A misspelled
extra silently costs zero. Large combinations require tests for a growing matrix even though
each extra is a small independent rule.

## 3. How the pattern solves it

The **Decorator** pattern wraps one object behind the same interface and adds behavior around
it. Decorators can be stacked, so callers compose a base coffee and several independent extras.

```mermaid
classDiagram
    class ICoffee {
        <<interface>>
        +Description
        +Price
    }
    class Espresso
    class Latte
    class CoffeeDecorator {
        <<abstract>>
        #Inner: ICoffee
    }
    class MilkDecorator
    class CaramelDecorator
    class WhippedCreamDecorator
    class DiscountDecorator

    ICoffee <|.. Espresso
    ICoffee <|.. Latte
    ICoffee <|.. CoffeeDecorator
    CoffeeDecorator <|-- MilkDecorator
    CoffeeDecorator <|-- CaramelDecorator
    CoffeeDecorator <|-- WhippedCreamDecorator
    CoffeeDecorator <|-- DiscountDecorator
    CoffeeDecorator o--> ICoffee
```

## 4. Walkthrough of the with code

[with_decorator_pattern/main.cs](./with_decorator_pattern/main.cs) defines `ICoffee` with
description and price properties. `Espresso` and `Latte` are base objects. `CoffeeDecorator`
stores an inner `ICoffee`, and each extra decorator delegates to that object before adding its
own text or price.

Stacked construction is a nested wrapper: caramel wraps milk wraps espresso. The order-sensitive
section compares decorator placement. Milk and caramel add fixed amounts, so swapping them gives
the same final description and price but different text order. Discount placement differs when
an extra itself affects price.

## 5. Variants

### Classic Decorator

- **Problem solved:** Adds behavior around one object while preserving the original interface.
- **Cost:** Construction is nested and some combinations need wrapper cleanup or validation.
- **Choose it:** Responsibilities can be added independently and the same interface remains
  useful.

### Stacked Decorators

- **Problem solved:** Composes many extras without a class for every combination.
- **Cost:** Deep wrappers can be harder to debug than a simple composed data record.
- **Choose it:** A customer or pipeline can combine several optional features.

### Order sensitivity

- **Problem solved:** Highlights decorators whose behavior depends on wrapping order.
- **Cost:** Some decorator combinations are commutative, while others are not, making rules
  hard to infer.
- **Choose it:** Operations such as discounts, compression, encryption, or formatting genuinely
  depend on order.

## 6. New problems this solution introduces

Decorators add wrapper objects and nested call chains. Identity comparisons may compare wrappers
rather than base objects. Invalid combinations can still be formed unless composition rules
reject or normalize them. Calls that transform state may become order-dependent. Debugging many
layers is harder than debugging one direct implementation.

## 7. When to use it

Use Decorator when optional responsibilities can wrap a core object independently and the wrapper
must preserve the core interface. It fits behavior pipelines and UI or I/O feature composition.

## 8. When NOT to use it, and the simpler alternative

Do not use Decorator for a fixed set of combinations or for configuration that is best stored as
data. Use direct properties or an options record. Use Strategy for one interchangeable algorithm,
not a stack of independent additions.

## 9. How to decide

1. Is there one core interface with optional, composable responsibilities?
2. If no, use a direct object or Strategy.
3. Can wrappers preserve the interface and compose in different combinations? Use Decorator.
4. Are operations order-sensitive? Document and test the stack order.

## 10. Commonly confused with

Decorator differs from **Strategy**: Strategy replaces an algorithm, while Decorator wraps
objects and adds behavior. It differs from **Proxy**: both wrap objects, but Proxy controls
access and Decorator adds responsibility. It differs from **Composite**: Composite represents
part-whole trees, while Decorator usually forms one wrapper chain.

## 11. Real examples in .NET

You can find Decorator-like APIs in .NET:

- `System.IO.Stream` implementations are wrapped by `BufferedStream`, `CryptoStream`, and
  `GZipStream`, which retain stream behavior while adding responsibilities.
- ASP.NET Core middleware stacks wrap HTTP handling and execute in an explicit order.
- Logging decorators and HTTP message handlers wrap existing implementations and add headers,
  retries, or telemetry.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/decorator_pattern/without_decorator_pattern/main.cs
dotnet run --file structural_patterns/decorator_pattern/with_decorator_pattern/main.cs
```

The naive program prints fixed espresso combinations. The with_ program prints base, stacked,
and order-sensitive decorator combinations.

## 13. Practice exercise

Add a size decorator that increases price and description. Show one order where decorator order
does not affect price and another where a discount and size decorator produce an order-sensitive
result.

## Interview questions

**How does Decorator differ from inheritance?**

Inheritance adds one fixed class relationship. Decorator wraps objects at runtime and can stack
independent behaviors in configurable combinations.

**Can Decorator preserve the component interface?**

Yes. Each decorator implements the same interface or base type and delegates to an inner
component before or after adding behavior.

**Why can decorator order matter?**

When operations affect shared state or subsequent calculations, one wrapper may transform input
before another wrapper sees it.
