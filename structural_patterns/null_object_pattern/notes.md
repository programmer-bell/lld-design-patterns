# Null Object Pattern

## 1. The problem: a concrete story

A background worker logs start and completion. Some applications provide a console logger,
while others disable logging. Every logger call should be safe, but application code should not
need an `if` before each call.

## 2. Why the naive solution fails

In [without_null_object_pattern/main.cs](./without_null_object_pattern/main.cs), `Worker`
accepts `ILogger?` and guards every log call. The guards disappear only when the caller supplies
a logger. A developer can forget a guard around a new error or completion log and receive a
`NullReferenceException`.

## 3. How the pattern solves it

The **Null Object** pattern provides an implementation that performs no action. It has the same
interface as a real implementation, so callers always invoke one object and never branch on a
missing dependency.

```mermaid
classDiagram
    class ILogger {
        <<interface>>
        +Information(string)
        +Error(string)
    }
    class ConsoleLogger
    class NullLogger {
        +Instance: NullLogger
    }
    class Worker {
        -ILogger _logger
        +Work()
    }

    ILogger <|.. ConsoleLogger
    ILogger <|.. NullLogger
    Worker o--> ILogger
```

## 4. Walkthrough of the with code

[with_null_object_pattern/main.cs](./with_null_object_pattern/main.cs) defines `NullLogger`
with a singleton-style instance. Its methods are intentionally empty. `Worker` always holds
`ILogger`, so logging calls need no null check.

The nullable section keeps `ILogger?` and uses `?.` guards. It shows that C# annotations and
operators improve code safety but do not provide a behavior when the dependency is absent.

## 5. Variants

### Null Object

- **Problem solved:** Replaces repeated null handling with one harmless implementation.
- **Cost:** A no-op can hide configuration mistakes or make missing optional behavior unclear.
- **Choose it:** Absence has a well-defined neutral behavior and every caller can use the shared
  interface.

### C# nullable reference types

- **Problem solved:** Marks possible absence in source and enables compiler null-state analysis.
- **Cost:** It is compile-time guidance, not a runtime object or guaranteed non-null invariant.
- **Choose it:** Missing values are meaningful and callers need to distinguish absence from a
  no-op behavior.

## 6. New problems this solution introduces

A Null Object can hide missing configuration or hide a bug that should stop the operation.
It can make it hard to observe whether the real implementation was used. If absence is
meaningful, a no-op result can be misleading. Nullable annotations require compiler and project
configuration; runtime null checks may still be needed at trust boundaries.

## 7. When to use it

Use Null Object for optional collaborators with a clear neutral behavior, such as disabled
logging, empty metrics collectors, no-op cache writers, or no-effect payment callbacks.

## 8. When NOT to use it, and the simpler alternative

Do not use it when missing data should be an error or when a caller must respond differently
to absence. Use a nullable reference or a result type and handle it explicitly. Do not replace
real domain data, required configuration, or payment credentials with a silent no-op.

## 9. How to decide

1. Does absence have a meaningful, observable "no action" behavior?
2. If no, return an error or use nullable/result types.
3. Can all caller code use one shared interface safely? Use Null Object.
4. If absence must remain distinguishable, keep nullable types and explicit guards.

## 10. Commonly confused with

Null Object differs from **Nullable Reference Types**: nullable annotations document possible
absence, while Null Object supplies behavior for absence. It differs from **Proxy**: a proxy
preserves an existing subject and can control access or cache behavior, while a no-op object
represents absence. It differs from **Strategy**: a Null Object is one neutral strategy for
optional behavior, not the general pattern for interchangeable algorithms.

## 11. Real examples in .NET

You can find null-object-like behavior in .NET:

- `System.IO.Stream.Null` is a stream that discards writes and reads no data.
- `Microsoft.Extensions.Logging.Abstractions.NullLogger` is a no-op logger implementation.
- `Microsoft.Extensions.Logging.Abstractions.NullLogger<T>` is the generic no-op logger variant.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/null_object_pattern/without_null_object_pattern/main.cs
dotnet run --file structural_patterns/null_object_pattern/with_null_object_pattern/main.cs
```

Both programs show disabled and console logging behavior. The with_ program also compares
nullable-reference handling against a no-op logger.

## 13. Practice exercise

Add a `MetricsCollector` interface with a no-op implementation. Compare a worker that accepts
`IMetricsCollector` versus `IMetricsCollector?`. Decide which code makes an absent metrics
configuration easier to detect.

## Interview questions

**What does a Null Object do?**

It implements the expected interface with neutral behavior, avoiding null checks in callers.

**Does nullable reference type analysis prevent null exceptions?**

No. It provides compile-time warnings and state analysis, but runtime null values can still
occur across untrusted boundaries or through reflection.

**When should you avoid Null Object?**

Avoid it when absence represents an error or caller action, and silently continuing would hide
a meaningful failure.
