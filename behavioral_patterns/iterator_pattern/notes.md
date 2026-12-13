# Iterator Pattern

## 1. The problem

A playlist is traversed forward, backward, and with filters. Callers should not know list indexes
or storage representation.

## 2. Why the naive solution fails

[without_iterator_pattern/main.cs](./without_iterator_pattern/main.cs) exposes `Count` and an
indexer. Reverse and filtered callers repeat storage loops and bounds logic.

## 3. How it solves it

Iterator exposes sequential access behind `MoveNext` or `IEnumerable<T>`.

```mermaid
classDiagram
    class IPlaylistIterator {
        <<interface>>
        +MoveNext() bool
        +Current
    }
    class CustomPlaylistIterator
    class Playlist {
        +CreateIterator()
        +GetEnumerator()
        +Reverse()
    }
    IPlaylistIterator <|.. CustomPlaylistIterator
    Playlist o--> IPlaylistIterator
```

## 4. Walkthrough

The with code shows a custom iterator, `IEnumerable<T>` with `yield`, reverse traversal, and
LINQ filtering.

## 5. Variants

Custom iterator gives explicit cursor control. `IEnumerable<T>` integrates with C# loops and LINQ.
Multiple traversal methods create independent cursors.

## 6. New problems

Incorrect enumeration modification can invalidate iteration. Independent traversals hold state.
Yield code defers execution until enumeration.

## 7. When to use

Use when collection traversal rules vary or storage representation should stay hidden.

## 8. When not

Use direct LINQ or indexed loops for a simple exposed list.

## 9. Decision

Use custom iterator for nonstandard cursor semantics; use `IEnumerable<T>` and yield for normal
sequential access.

## 10. Confusion

Iterator differs from Enumerable: an enumerator represents cursor state, while a collection
implements enumerable behavior.

## 11. .NET examples

`IEnumerable<T>`, `IEnumerator<T>`, LINQ, and `yield return` implement iterator concepts.

## 12. Run

```bash
dotnet run --file behavioral_patterns/iterator_pattern/without_iterator_pattern/main.cs
dotnet run --file behavioral_patterns/iterator_pattern/with_iterator_pattern/main.cs
```

## 13. Practice

Add shuffle traversal that yields each song once from a deterministic index order.

**What does yield do?** It creates a state-machine enumerator.

**Why use a custom iterator?** When traversal state or movement differs from normal enumeration.

**Can multiple iterators share a collection?** Yes, independent cursors may enumerate it.
