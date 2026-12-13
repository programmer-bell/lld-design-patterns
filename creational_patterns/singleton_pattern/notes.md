# Singleton Pattern

## 1. The problem: a concrete story

A production service loads application settings such as environment name and API timeout.
Many components read those settings while requests run concurrently. The settings should come
from one shared, correctly initialized configuration rather than independently loaded copies.

## 2. Why the naive solution fails

In [without_singleton_pattern/main.cs](./without_singleton_pattern/main.cs),
`AppConfiguration.Load()` creates a new object on every call. The primary and worker components
may hold different instances and load counts prove that initialization happened more than once.
As a change request requires all callers to share state, caching would need to be added safely
and consistently across components.

## 3. How the pattern solves it

The **Singleton** pattern restricts a class to one instance and exposes it through a stable
access point. The instance is constructed once and later returned to all callers.

```mermaid
classDiagram
    class IAppConfiguration {
        <<interface>>
        +Environment
        +ApiTimeoutSeconds
    }
    class AppConfigurationBase {
        <<abstract>>
    }
    class EagerAppConfiguration
    class LockAppConfiguration
    class DoubleCheckedAppConfiguration
    class LazyAppConfiguration
    class NestedHolderAppConfiguration

    IAppConfiguration <|.. AppConfigurationBase
    AppConfigurationBase <|-- EagerAppConfiguration
    AppConfigurationBase <|-- LockAppConfiguration
    AppConfigurationBase <|-- DoubleCheckedAppConfiguration
    AppConfigurationBase <|-- LazyAppConfiguration
    AppConfigurationBase <|-- NestedHolderAppConfiguration
```

## 4. Walkthrough of the with code

[with_singleton_pattern/main.cs](./with_singleton_pattern/main.cs) defines one shared
configuration interface and five singletons. `Parallel.For` starts 32 concurrent calls for each
variant and compares returned object references. Each implementation also increments an
initialization count before returning the shared instance.

The eager variant initializes the static field as soon as its type is used. The lock variant
serializes access. The double-checked variant checks once outside the lock and once inside.
`Lazy<T>` delegates publication to the runtime. The nested holder relies on class initialization
of a private holder only at first access.

## 5. Variants

### Eager initialization

- **Problem solved:** Guarantees a single construction with no custom synchronization code.
- **Cost:** Initializes at type use even if the singleton is never needed.
- **Choose it:** Construction is inexpensive and the singleton is always required.

### Lock

- **Problem solved:** Makes lazy initialization explicit and easy to reason about.
- **Cost:** Every access acquires a lock.
- **Choose it:** The singleton is rare in hot paths and clarity matters more than allocation
  of an already-correct lock implementation.

### Double-checked lock

- **Problem solved:** Adds a fast path for already-published instances while retaining lazy,
  thread-safe construction.
- **Cost:** More synchronization code and an easy place to introduce publication bugs.
- **Choose it:** Laziness and a read-heavy hot path justify the added complexity.

### Lazy<T>

- **Problem solved:** Handles lazy construction and thread safety in a standard runtime type.
- **Cost:** It adds a wrapper object and one standard library API to learn.
- **Choose it:** The singleton can use `LazyThreadSafetyMode.ExecutionAndPublication` and no
  custom lock is needed.

### Static nested holder

- **Problem solved:** Provides lazy initialization through the CLR's one-time class initializer.
- **Cost:** The holder pattern is less immediately obvious to every reader.
- **Choose it:** A clean lazy singleton is needed and no custom initialization callback is
  required.

## 6. New problems this solution introduces

A Singleton creates process-wide state, can make tests depend on shared state, and can hide
dependencies behind static access. It also makes lifetime and reconfiguration decisions global.
A static implementation can be initialized once too early or hold resources longer than expected.

## 7. When to use it

Use a Singleton when exactly one process-wide coordinator is genuinely required, such as a
runtime configuration snapshot or hardware-level manager. The resource must be safe to share
and its lifetime must match the process.

## 8. When NOT to use it, and the simpler alternative

Do not use it for ordinary business objects or whenever dependencies need separate lifetimes.
Inject an immutable configuration object or register it as a singleton in an application's
composition root. In modern dependency-injected applications, lifetime configuration is usually
a clearer alternative to a static singleton class.

## 9. How to decide

1. Does the application require exactly one shared instance, not merely one convenient object?
2. If no, pass or inject a normal instance.
3. Is eager construction acceptable? Choose eager initialization.
4. Otherwise, prefer `Lazy<T>` or a static nested holder over hand-written locking.
5. Use lock or double-checked lock only if they are needed for a specific constraint or teaching
   the underlying mechanism.

## 10. Commonly confused with

Singleton is not a **Static Class**: a Singleton is an instance and can implement interfaces,
while a static class contains only static members. It is not a **Cache**: a cache may contain
many entries and eviction policies, while Singleton guarantees one instance. It is not
**Dependency Injection**: DI controls lifetimes and may still configure a scoped or singleton
service.

## 11. Real examples in .NET

You can find singleton lifetime patterns in .NET applications:

- `System.Text.Encoding.UTF8` exposes shared encoding instances rather than requiring callers to
  create a separate encoding for ordinary operations.
- A host can register configuration and logging services with a singleton lifetime. This is
  application composition, not a static member with a private constructor.
- `System.Threading.SynchronizationContext.Current` is ambient shared context rather than a
  Singleton implementation and is not a general substitute for it.

## 12. How to run both programs

```bash
dotnet run --file creational_patterns/singleton_pattern/without_singleton_pattern/main.cs
dotnet run --file creational_patterns/singleton_pattern/with_singleton_pattern/main.cs
```

The first program creates two independent objects. The second starts 32 real concurrent calls
for each variant and reports that all calls receive one instance with one initialization.

## 13. Practice exercise

Change the configuration into an immutable snapshot that can be replaced during a controlled
test. Compare a static Singleton implementation with registration of one instance in a composition
root. Then add concurrent reads and verify that neither approach reinitializes the snapshot.

## Interview questions

**Why is double-checked locking useful?**

It avoids locking after initialization, while the second check under the lock prevents two
threads from constructing separate instances during publication.

**Why prefer Lazy<T> or a nested holder in C#?**

They use runtime-supported or CLR-supported initialization semantics, reducing custom memory
and synchronization code.

**Can Singleton break testability?**

Yes. Static, process-wide state makes tests depend on one shared object and can leak state
between tests unless the state is reset or replaced by configuration.
