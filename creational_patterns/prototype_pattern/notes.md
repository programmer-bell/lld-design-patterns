# Prototype Pattern

## 1. The problem: a concrete story

A game world spawns goblins repeatedly. A goblin template stores a name, health, damage,
location, and mutable loot list. Each spawn should begin as a copy of the template, then change
its location or inventory without corrupting another spawn.

## 2. Why the naive solution fails

In [without_prototype_pattern/main.cs](./without_prototype_pattern/main.cs), the spawner
copies every field by hand. The loot list is assigned by reference, so a key added to one spawn
also appears in the template and other spawns. Every new field in `Enemy` requires another
manual copy assignment.

## 3. How the pattern solves it

The **Prototype** pattern creates a copy by cloning an existing configured object instead of
calling a constructor or factory for every copy. A shallow clone copies the object's fields;
a deep clone also creates independent copies of mutable reference fields.

```mermaid
classDiagram
    class EnemyPrototype {
        <<abstract>>
        +Name
        +Health
        +Damage
        +Location
        +Loot
        +Clone() EnemyPrototype
    }
    class ShallowEnemy
    class DeepEnemy
    class EnemyPrototypeRegistry {
        +Register(key, prototype)
        +Create(key, location) DeepEnemy
    }

    EnemyPrototype <|-- ShallowEnemy
    EnemyPrototype <|-- DeepEnemy
    EnemyPrototypeRegistry o--> EnemyPrototype
```

## 4. Walkthrough of the with code

[with_prototype_pattern/main.cs](./with_prototype_pattern/main.cs) shows three variants.
`ShallowEnemy.Clone` uses `MemberwiseClone`, so string and numeric fields are copied but loot
remains shared. `DeepEnemy.Clone` copies the loot list and creates independent spawn state.
`EnemyPrototypeRegistry` stores names such as `goblin` and `boss`, then clones the selected
template and assigns a location.

## 5. Variants

### Shallow copy

- **Problem solved:** Copies the object cheaply when all referenced fields are immutable or
  intentionally shared.
- **Cost:** Mutating a referenced list or object can affect the template and sibling clones.
- **Choose it:** The object mainly contains value types or immutable references and sharing is
  part of the design.

### Deep copy

- **Problem solved:** Gives each clone independent mutable state.
- **Cost:** It requires recursive copying for every nested mutable field and can be expensive.
- **Choose it:** Spawn state must remain isolated and its nested objects are safe to copy.

### Prototype registry

- **Problem solved:** Names and stores ready-to-clone templates for key-based spawn lookup.
- **Cost:** Registry initialization and prototype-key validation add startup and lookup policy.
- **Choose it:** Designers or configuration use stable names to select preconfigured objects.

## 6. New problems this solution introduces

Prototype cloning can copy private cache or large graph state unnecessarily. It can also hide
which fields are shared in shallow clones. Cycles, serialization, and polymorphic nested objects
make deep-copy logic harder. Registry entries need stable lifecycle and test coverage for unknown
keys.

## 7. When to use it

Use Prototype when an existing configured instance is a better starting point than a constructor,
when creating objects is expensive, or when many variations begin from one template.

## 8. When NOT to use it, and the simpler alternative

Do not use it for simple immutable records or objects whose constructor clearly expresses all
required state. Use a copy constructor or manual initializer if only one copy is needed. Use
Factory instead when the main problem is choosing a new implementation.

## 9. How to decide

1. Can a constructor or object initializer explain all creation clearly? Use that simpler route.
2. Is mutating a clone expected not to affect the template or siblings? Choose deep copy.
3. Is sharing nested data intentional and safe? A shallow copy may be sufficient.
4. Are many named templates needed? Add a prototype registry.

## 10. Commonly confused with

Prototype differs from **Factory**: Factory chooses or constructs a new implementation, while
Prototype starts from an existing instance. It differs from **Builder**: Builder assembles
fields over several steps, while Prototype derives a copy. It differs from **Flyweight**:
Prototype clones complete runtime objects, while Flyweight shares intrinsic immutable state
between objects.

## 11. Real examples in .NET

You can find prototype-like behavior in .NET:

- `System.ICloneable` provides `Clone`, but its shallow-versus-deep contract is not guaranteed;
  a type-defined clone method is more explicit.
- `record` types support `with` expressions that copy a data object and replace selected fields.
- `Memory<T>.Clone` and span-related APIs copy storage-like values rather than arbitrary object
  graphs, so they demonstrate copying semantics but are not classical object prototypes.

## 12. How to run both programs

```bash
dotnet run --file creational_patterns/prototype_pattern/without_prototype_pattern/main.cs
dotnet run --file creational_patterns/prototype_pattern/with_prototype_pattern/main.cs
```

The naive program shows the template and two manually copied spawns. The with_ program shows
shared loot under shallow copy, isolated loot under deep copy, and registry-based boss spawning.

## 13. Practice exercise

Add an equipped weapon object to `EnemyPrototype`. Make a deep clone copy that weapon, then
compare location-only changes and weapon changes across two spawns.

## Interview questions

**What is the difference between shallow and deep copy?**

A shallow copy duplicates the top-level object and shares reference fields. A deep copy also
duplicates mutable referenced objects.

**When does MemberwiseClone return a shallow copy?**

`MemberwiseClone` copies field values on the object, so it does not recursively clone referenced
objects. A type can add explicit deep-copy logic after that operation.

**Why use a prototype registry?**

It gives named, ready-configured clones to callers and can centralize new templates without
changing copy constructors or a long factory switch.
