# Memento Pattern

## 1. The problem

An editor needs undo snapshots while callers should not mutate private editor state.

## 2. Why naive code fails

Direct tuple or mutable state exposes restoration data and no history limit or encapsulation.

## 3. How it solves it

Originator creates an opaque snapshot; caretaker stores it; originator restores it.

```mermaid
classDiagram
    class IEditorMemento {
        <<interface>>
        +CreatedAt
    }
    class EditorMemento
    class Editor {
        +Save() IEditorMemento
        +Restore(IEditorMemento)
    }
    class HistoryCaretaker {
        +Save(IEditorMemento)
        +Undo() IEditorMemento
    }
    IEditorMemento <|.. EditorMemento
    Editor --> EditorMemento
    HistoryCaretaker o--> IEditorMemento
```

## 4. Variants

Wide interface lets originator read private snapshot data. Narrow interface exposes only a marker
or public metadata to callers. A caretaker bounds history.

## 5. New problems

Snapshots consume memory and deep-copying state can be expensive.

## 6. When to use

Use for bounded undo, rollback, checkpoints, and transactional state.

## 7. When not

Use immutable state or event sourcing when snapshots are less useful than retained changes.

## 8. Decide

Use opaque narrow mementos to protect private state and limit history.

## 9. Confusion

Memento differs from Prototype: Prototype clones a live object, while Memento stores recoverable
state for originator rollback.

## 10. Examples

Editor undo stacks, game save states, and transaction rollback use memento concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/memento_pattern/without_memento_pattern/main.cs
dotnet run --file behavioral_patterns/memento_pattern/with_memento_pattern/main.cs
```

## 12. Practice

Add redo and a 3-snapshot limit.

**What is wide interface?** Private or originator-only access to snapshot state.

**What is narrow interface?** Metadata or opaque state exposed to caretakers.

**Where is history kept?** In caretaker, not in snapshot consumers.
