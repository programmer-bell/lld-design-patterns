# Observer Pattern

## 1. The problem: a concrete story

A stock tracker changes price while dashboards, email alerts, and audit displays react. The
tracker should publish updates without knowing every subscriber type.

## 2. Why the naive solution fails

In [without_observer_pattern/main.cs](./without_observer_pattern/main.cs), the tracker directly
holds display and email lists and updates each one. Adding an audit subscriber requires a new
list and update call in the subject.

## 3. How the pattern solves it

The **Observer** pattern gives subjects a subscription mechanism. Observers receive notifications
when subject state changes.

```mermaid
classDiagram
    class IStockObserver {
        <<interface>>
        +Update(StockPriceUpdate)
    }
    class ClassicStock {
        +Attach(IStockObserver)
        +SetPrice(decimal)
    }
    class ClassicDisplayObserver
    class ClassicEmailObserver
    IStockObserver <|.. ClassicDisplayObserver
    IStockObserver <|.. ClassicEmailObserver
    ClassicStock o--> IStockObserver
```

## 4. Walkthrough

The with code shows classic observers, C# `event`, and `IObservable<T>` subscriptions.

## 5. Variants

### Classic observer

- **Problem solved:** Subscriber objects implement a common update interface.
- **Cost:** Subscription lifecycle and memory retention must be managed.

### C# event

- **Problem solved:** Uses the language event pattern and multicast delegates.
- **Cost:** Events need explicit sender and argument types.

### IObservable<T>

- **Problem solved:** Adds completion/error semantics and `IDisposable` subscriptions.
- **Cost:** More protocol code than a simple event.

## 6. New problems

Notifications can create memory leaks, unexpected blocking, reentrancy, and event storms. Update
ordering is not guaranteed unless the implementation defines it.

## 7. When to use it

Use Observer when several components need to react to state changes.

## 8. When NOT to use it

Do not use it for one direct method call or when the subject and observer share a strict,
single synchronous workflow.

## 9. How to decide

1. Is there one state source and many independent reactions?
2. Is C# event syntax enough? Use `event`.
3. Do subscriptions need completion/error protocol? Use `IObservable<T>`.

## 10. Commonly confused with

Observer differs from **Mediator**: Mediator centralizes communication, while Observer publishes
state changes to subscribed consumers.

## 11. Real examples

C# events, `IObservable<T>`, .NET event handlers, and reactive UI bindings use observer concepts.

## 12. Run

```bash
dotnet run --file behavioral_patterns/observer_pattern/without_observer_pattern/main.cs
dotnet run --file behavioral_patterns/observer_pattern/with_observer_pattern/main.cs
```

## 13. Practice and interview questions

Add unsubscribe support and verify the classic display stops receiving updates.

**How does Observer decouple subjects?** Subjects publish through subscription abstractions.

**How does C# event differ from interface observer?** Events use multicast delegates.

**Why dispose IObservable subscriptions?** To stop notifications and release observer references.
