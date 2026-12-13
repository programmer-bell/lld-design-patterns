# Strategy Pattern

## 1. The problem: a concrete story

A checkout must calculate a final discount from regular, member, or seasonal rules. The sales
team also expects campaign rules to be added and tested independently.

## 2. Why the naive solution fails

In [without_strategy_pattern/main.cs](./without_strategy_pattern/main.cs), one switch chooses
discount behavior. Adding a campaign or policy combination requires editing `Calculate`, and
branch selection is duplicated by callers that already know the policy name.

## 3. How the pattern solves it

The **Strategy** pattern puts interchangeable algorithms behind one interface or delegate.
The context holds a strategy and delegates the calculation to it.

```mermaid
classDiagram
    class IDiscountStrategy {
        <<interface>>
        +Calculate(decimal) decimal
    }
    class RegularDiscountStrategy
    class MemberDiscountStrategy
    class SeasonalDiscountStrategy
    class Checkout {
        -IDiscountStrategy strategy
        +SetStrategy(IDiscountStrategy)
        +Calculate(decimal) decimal
    }
    IDiscountStrategy <|.. RegularDiscountStrategy
    IDiscountStrategy <|.. MemberDiscountStrategy
    IDiscountStrategy <|.. SeasonalDiscountStrategy
    Checkout o--> IDiscountStrategy
```

## 4. Walkthrough of the with code

[with_strategy_pattern/main.cs](./with_strategy_pattern/main.cs) defines `IDiscountStrategy`.
`Checkout` stores and replaces the strategy through `SetStrategy`. A separate section uses
`Func<decimal, decimal>` delegates for short, local policies.

## 5. Variants

### Interface-based strategy

- **Problem solved:** Gives algorithms named types and explicit testable behavior.
- **Cost:** A class is needed for every policy.
- **Choose it:** Rules are complex, reusable, or need state.

### Func delegate strategy

- **Problem solved:** Supports a small calculation with a local function or lambda.
- **Cost:** Delegate behavior is harder to discover and reuse than named types.
- **Choose it:** The algorithm is stateless and short.

## 6. New problems this solution introduces

Strategies add context/strategy wiring and may expose mutable state. Callers still need to select
a strategy. Many tiny classes can be excessive for a one-line calculation.

## 7. When to use it

Use Strategy when one operation has several interchangeable algorithms or policies.

## 8. When NOT to use it

Do not use it for one fixed rule or a two-case switch that never grows. Direct conditional code
is simpler.

## 9. How to decide

1. Is the algorithm expected to vary independently?
2. If no, keep direct code.
3. Is the rule complex or stateful? Use an interface.
4. Is it short and stateless? Use a delegate.

## 10. Commonly confused with

Strategy differs from **State**: Strategy selects an algorithm, while State models behavior that
changes with lifecycle transitions. It differs from **Template Method**: Strategy delegates an
algorithm, while Template Method fixes a pipeline and varies steps.

## 11. Real examples in .NET

You can find Strategy-like APIs in LINQ predicates, `Comparer<T>`, and `IComparer<T>`,
`IEqualityComparer<T>`, and `StringComparer` implementations. They compare objects through
interchangeable algorithms.

## 12. How to run both programs

```bash
dotnet run --file behavioral_patterns/strategy_pattern/without_strategy_pattern/main.cs
dotnet run --file behavioral_patterns/strategy_pattern/with_strategy_pattern/main.cs
```

Both calculate regular, member, and seasonal prices from a 100-unit subtotal.

## 13. Practice exercise

Add a campaign strategy that subtracts 10 after member discount. Compare interface and delegate
implementations.

## Interview questions

**Why use Strategy?** To replace conditional algorithm selection with interchangeable objects.

**What is the role of the context?** It retains and delegates to a strategy.

**Can delegates replace strategy classes?** Yes for short stateless algorithms.
