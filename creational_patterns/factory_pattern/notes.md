# Factory Pattern

## 1. The problem: a concrete story

An alert service must send a notification by email, SMS, or push. The application receives the
channel as a string and needs to format and transmit the request correctly. The channel is a
customer choice, a configuration value, or an external event rather than a compile-time class
choice.

## 2. Why the naive solution fails

In [without_factory_pattern/main.cs](./without_factory_pattern/main.cs),
`NotificationService.Send` contains an `if-else` chain. Adding WhatsApp means changing that
method and adding its sending code. Every additional branch makes the central condition larger.
A typo or a forgotten branch can leave a supported channel without a working sender.

## 3. How the pattern solves it

The **Factory** pattern puts object creation behind an operation. Application code asks for a
sender and sends through a shared interface; it does not construct and manage the transport
classes itself.

```mermaid
classDiagram
    class NotificationSender {
        <<abstract>>
        +Send(NotificationRequest)
    }
    class EmailSender
    class SmsSender
    class PushSender
    class SimpleNotificationFactory {
        +Create(channel) NotificationSender
    }
    class NotificationSenderFactory {
        <<abstract>>
        +Channel
        +Create() NotificationSender
        +Send(NotificationRequest)
    }
    class NotificationSenderRegistry {
        +Register(channel, creator)
        +Send(channel, notification)
    }

    NotificationSender <|-- EmailSender
    NotificationSender <|-- SmsSender
    NotificationSender <|-- PushSender
    SimpleNotificationFactory ..> NotificationSender
    NotificationSenderFactory <|-- EmailSenderFactory
    NotificationSenderFactory <|-- SmsSenderFactory
    NotificationSenderFactory <|-- PushSenderFactory
    NotificationSenderFactory ..> NotificationSender
    NotificationSenderRegistry o--> NotificationSender
```

## 4. Walkthrough of the with code

[with_factory_pattern/main.cs](./with_factory_pattern/main.cs)
first defines `NotificationSender`, an abstraction that all transports implement. It then shows
three ways to create that abstraction:

1. A simple factory maps a channel name to a concrete sender.
2. A factory-method hierarchy lets each channel factory create its own sender.
3. A registry stores channel names with functions that create senders.

All variants produce the same email, SMS, and push output as the naive implementation.

## 5. Variants

### Simple Factory

- **Problem solved:** Hides concrete constructors behind one channel-based creation operation.
- **Cost:** A central switch or `if` chain still must be updated for every new type.
- **Choose it:** The set of types is small and changes rarely.

### Factory Method

- **Problem solved:** Lets subclasses decide which concrete object to create while reusing one
  creation-and-send workflow.
- **Cost:** Each concrete type needs a factory class, so it adds more classes.
- **Choose it:** Object creation has a small polymorphic family and each factory has its own
  behavior or configuration.

### Registry-based Factory

- **Problem solved:** New types can be registered by name without editing a central switch.
- **Cost:** Registration must happen at startup or at composition time, and typos are detected
  during lookup unless tests cover the registration.
- **Choose it:** Types are discovered through configuration or plugins and registration is
  already a natural extension point.

## 6. New problems this solution introduces

Factories add a second type or registration step before the application can use an object.
Simple Factory may merely move a switch instead of removing its updates. Factory Method adds
classes. A registry can hide missing or duplicate registrations until runtime. Factory code also
needs tests for unknown channels and construction failures.

## 7. When to use it

Use a factory when application code should not choose or construct implementation classes directly,
when the set of implementations follows a shared abstraction, or when configuration determines
which implementation is needed.

## 8. When NOT to use it, and the simpler alternative

Do not add a factory for one implementation or for a choice that never varies. Constructing the
object directly is clearer. A small switch in a composition root is also simpler than an elaborate
registry for a fixed, rare set of values.

## 9. How to decide

1. Does caller code need to choose a concrete implementation at runtime?
2. If no, create it directly.
3. If yes, is the implementation set small and mostly fixed? Use Simple Factory.
4. Does each implementation need its own factory behavior or a stable workflow? Use Factory Method.
5. Do implementations need to be added by configuration or registration? Use a registry.

## 10. Commonly confused with

Factory differs from **Abstract Factory**: Factory creates one type of product, while Abstract
Factory creates a coordinated family of related products. It differs from **Builder**: Factory
chooses a class, while Builder assembles one complex object in steps. It differs from **Strategy**:
Factory decides which implementation to create, while Strategy supplies interchangeable behavior
after creation.

## 11. Real examples in .NET

You can find similar ideas in the .NET BCL:

- `System.Net.Http.IHttpMessageHandler` implementations are selected and composed by
  `HttpClientFactory`, which centralizes creation and lifetime policy.
- `Microsoft.Extensions.Logging.ILoggerProvider.CreateLogger` creates logger objects for named
  categories.
- `System.Text.Json.JsonSerializer` is a facade-like entry point, not a classic factory hierarchy,
  and is better described as a polymorphic creation API for serializer behavior.

## 12. How to run both programs

```bash
dotnet run --file creational_patterns/factory_pattern/without_factory_pattern/main.cs
dotnet run --file creational_patterns/factory_pattern/with_factory_pattern/main.cs
```

Both programs use the same email, SMS, and push scenario.

## 13. Practice exercise

Add a WhatsApp sender. In the naive program, add the branch and sending method. In the factory
program, add the sender and register or configure it. Then compare which file has to change.

## Interview questions

**What is the difference between Simple Factory and Factory Method?**

Simple Factory is usually one creation method, while Factory Method makes creation an overridable
operation in a class hierarchy.

**When is a registry factory preferable?**

When implementations are added dynamically or by configuration and callers should not depend on
a compile-time switch of concrete types.

**Does Factory Method remove all `if` statements?**

No. It moves the choice to composition or concrete factory selection. It reduces branching in
business code but still needs some point that decides which factory to use.
