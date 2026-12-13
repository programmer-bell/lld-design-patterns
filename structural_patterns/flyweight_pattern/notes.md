# Flyweight Pattern

## 1. The problem: a concrete story

A text editor stores thousands of characters. Many characters repeat the same font, size, and
bold state, while only the character, row, and column differ. Copying formatting into every
character wastes memory and makes style changes harder.

## 2. Why the naive solution fails

In [without_flyweight_pattern/main.cs](./without_flyweight_pattern/main.cs), each
`CharacterCell` owns formatting and position. Repeated "A Arial 12 normal" cells duplicate
font and size state. Adding thousands of characters multiplies that memory.

## 3. How the pattern solves it

The **Flyweight** pattern separates intrinsic state that is shared from extrinsic state supplied
at call time. A factory returns one object per intrinsic style, while row and column stay outside
the shared object.

```mermaid
classDiagram
    class CharacterStyle {
        +Font
        +FontSize
        +Bold
    }
    class ICharacterFlyweight {
        <<interface>>
        +Render(char, int row, int column)
    }
    class CharacterGlyph
    class CharacterStyleFactory {
        +Get(font, fontSize, bold) ICharacterFlyweight
    }
    class CharacterPosition {
        +Symbol
        +Row
        +Column
        +Style
    }

    ICharacterFlyweight <|.. CharacterGlyph
    CharacterGlyph o--> CharacterStyle
    CharacterStyleFactory o--> ICharacterFlyweight
    CharacterPosition o--> ICharacterFlyweight
```

## 4. Walkthrough of the with code

[with_flyweight_pattern/main.cs](./with_flyweight_pattern/main.cs) records intrinsic formatting
in `CharacterStyle`. `CharacterGlyph` stores that style and renders a character with position
arguments supplied by the caller.

`CharacterStyleFactory` returns flyweights keyed by style. `TextDocument` stores
`CharacterPosition` entries containing the symbol, row, column, and shared style reference.
Three normal A cells share one style object, while bold B uses another.

## 5. Variants

### Intrinsic and extrinsic state

- **Problem solved:** Shared immutable formatting is kept apart from per-character position.
- **Cost:** Call methods must pass extrinsic state, and mutable shared state becomes unsafe.
- **Choose it:** Many objects repeat the same immutable state and can receive context per call.

### Flyweight factory

- **Problem solved:** Reuses one flyweight for an equivalent intrinsic key.
- **Cost:** Factory lookup and key design add work and memory for the registry itself.
- **Choose it:** Many repeated style combinations are likely and key comparison is inexpensive.

## 6. New problems this solution introduces

Flyweight requires careful ownership of immutable state. A mutable flyweight can leak changes
across unrelated characters. Extrinsic parameters can make APIs less convenient. Factory keys
must be complete and stable. If repeated states are rare, the factory may add complexity without
meaningful memory savings.

## 7. When to use it

Use Flyweight when a large number of fine-grained objects share the same immutable state and
memory or object-count reduction is important.

## 8. When NOT to use it, and the simpler alternative

Do not use Flyweight for a small editor, a few objects, or when every object needs unique mutable
state. Store formatting directly or use simple style references instead. Use Prototype when the
goal is copying configured objects rather than sharing intrinsic state.

## 9. How to decide

1. Are there many objects with repeated immutable state?
2. If no, keep state in normal objects.
3. Can shared state be separated from position or context?
4. Will factory reuse likely save more memory than the registry costs? Add Flyweight.

## 10. Commonly confused with

Flyweight differs from **Singleton**: Flyweight can have many shared instances by key, while
Singleton permits one instance overall. It differs from **Prototype**: Prototype copies a
template, while Flyweight reuses shared intrinsic state. It differs from **Composite**:
Composite forms a whole-part tree, while Flyweight shares fine-grained state.

## 11. Real examples in .NET

You can find Flyweight-like behavior in .NET:

- `System.String.Intern` reuses interned string references for equal strings, although interns
  are managed by a runtime table and are not a general UI flyweight.
- Immutable value types and small enum-like formatting objects can share references or avoid
  copying through compiler/runtime optimizations.
- Font and glyph caches in graphics and text systems reuse shared font or glyph assets while
  storing document positions separately.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/flyweight_pattern/without_flyweight_pattern/main.cs
dotnet run --file structural_patterns/flyweight_pattern/with_flyweight_pattern/main.cs
```

Both programs render three normal A characters and one bold B character. The with_ program
reports that repeated normal styles return the same shared object.

## 13. Practice exercise

Add a 16px italic style and insert several characters using it. Confirm that all matching
characters receive the same flyweight while their row and column differ.

## Interview questions

**What is intrinsic state?**

Intrinsic state is immutable information shared by many fine-grained objects, such as font,
size, or color.

**What is extrinsic state?**

Extrinsic state is context supplied for one use, such as character position or document symbol.

**When does Flyweight stop helping?**

When objects have few repeats or mostly unique mutable state, the factory and shared-state
separation can cost more than storing a normal object.
