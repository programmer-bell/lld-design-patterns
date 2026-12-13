# Bridge Pattern

## 1. The problem: a concrete story

A remote system supports televisions and radios. Basic remotes toggle power and adjust volume.
Advanced remotes add mute and channel or frequency selection. Coupling each remote to every
device creates many remote-device combinations.

## 2. Why the naive solution fails

In [without_bridge_pattern/main.cs](./without_bridge_pattern/main.cs), `TvRemote` directly
owns `TvDevice` and `RadioRemote` directly owns `RadioDevice`. A new remote feature must be
copied into both classes. A new device requires a complete remote wrapper and duplicate power
or volume logic.

## 3. How the pattern solves it

The **Bridge** pattern separates an abstraction from implementation behind an interface. A
remote can combine at runtime with any device implementation, while each hierarchy evolves
independently.

```mermaid
classDiagram
    class IDevice {
        <<interface>>
        +IsOn
        +Volume
        +Channel
        +TogglePower()
        +SetVolume(int)
        +SetChannel(int)
    }
    class TvDevice
    class RadioDevice
    class BasicRemote {
        #Device: IDevice
        +TogglePower()
        +VolumeUp()
        +VolumeDown()
    }
    class AdvancedRemote {
        +Mute()
        +SetChannel(int)
    }

    IDevice <|.. TvDevice
    IDevice <|.. RadioDevice
    BasicRemote o--> IDevice
    BasicRemote <|-- AdvancedRemote
```

## 4. Walkthrough of the with code

[with_bridge_pattern/main.cs](./with_bridge_pattern/main.cs) defines `IDevice` for TV and radio
operations. `BasicRemote` stores one implementation and delegates power and volume.
`AdvancedRemote` extends the abstraction with mute and channel control.

The same basic remote can wrap a TV or radio. The advanced remote can use either implementation
and only calls the shared `IDevice` operations.

## 5. Variants

### Basic Bridge

- **Problem solved:** Separates a simple remote abstraction from concrete device operations.
- **Cost:** Every abstraction depends on a complete implementation interface.
- **Choose it:** Remote behavior and device behavior vary independently.

### Refined Abstraction

- **Problem solved:** Adds features to a remote without modifying concrete devices.
- **Cost:** Advanced behavior can depend on device-specific capabilities hidden in the interface.
- **Choose it:** There are multiple abstraction levels such as basic and premium remotes.

## 6. New problems this solution introduces

Bridge adds interfaces and constructor wiring. A generic implementation interface can become
too broad or expose unsupported device operations. Changes to a shared interface affect both
remote and device hierarchies. It can be overkill for two fixed classes that never grow.

## 7. When to use it

Use Bridge when two aspects vary independently and combinations would create a large subclass
matrix. It fits device APIs, rendering backends, remote controls, and persistence implementations.

## 8. When NOT to use it, and the simpler alternative

Do not use Bridge for one fixed abstraction and one fixed implementation. Use composition or
direct delegation. Use Strategy if only one algorithm varies and no separate abstraction
hierarchy is needed.

## 9. How to decide

1. Do two independent dimensions need many combinations?
2. If no, use direct classes or composition.
3. Can both sides implement narrow interfaces? Use Bridge.
4. Does an abstraction need richer convenience features? Add a refined abstraction.

## 10. Commonly confused with

Bridge differs from **Adapter**: Bridge is a planned separation of abstractions, while Adapter
connects incompatible existing interfaces. It differs from **Strategy**: Strategy swaps one
algorithm, while Bridge separates two independent hierarchies. It differs from **Abstract
Factory**: Abstract Factory creates related product families, while Bridge composes one
abstraction with one implementation.

## 11. Real examples in .NET

You can find Bridge-like patterns in .NET:

- `System.IO.Stream` separates stream abstractions from backing implementations such as file,
  memory, network, and compression streams.
- `HttpClient` and `HttpMessageHandler` separate request behavior from transport handlers.
- Logging abstractions and provider implementations let application code vary independently
  from concrete logging backends.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/bridge_pattern/without_bridge_pattern/main.cs
dotnet run --file structural_patterns/bridge_pattern/with_bridge_pattern/main.cs
```

Both programs control TV and radio-like devices. The with_ program additionally demonstrates
advanced channel and mute operations.

## 13. Practice exercise

Add a smart speaker as a third implementation of `IDevice`. Verify that both `BasicRemote`
and `AdvancedRemote` can operate it without changing device-specific remote classes.

## Interview questions

**What two hierarchies does Bridge separate?**

It separates an abstraction such as remote control from an implementation such as device.

**What is a refined abstraction?**

A subclass or richer abstraction that adds operations while continuing to delegate through the
same implementation interface.

**How does Bridge differ from inheritance?**

Inheritance combines behavior into a class at compile time. Bridge composes abstractions and
implementations at runtime.
