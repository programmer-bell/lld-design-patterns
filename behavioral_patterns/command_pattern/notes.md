# Command Pattern

## 1. The problem

A text editor executes insert operations and needs undo, redo, macros, and deferred execution.
Direct editor mutations cannot remember how to reverse or replay themselves.

## 2. Why naive code fails

The naive editor exposes mutable text and insert methods. Undo requires inspecting the text and
knowing which operation happened; macros and queues need separate application code.

## 3. How it solves it

Command wraps an action and optional undo. Invokers retain command history or queued commands.

```mermaid
classDiagram
    class ICommand {
        <<interface>>
        +Execute()
        +Undo()
    }
    class InsertCommand
    class MacroCommand
    class CommandInvoker
    class CommandQueue
    class TextEditor
    ICommand <|.. InsertCommand
    ICommand <|.. MacroCommand
    InsertCommand --> TextEditor
    MacroCommand o--> ICommand
    CommandInvoker o--> ICommand
    CommandQueue o--> ICommand
```

## 4. Variants

Undo/redo uses history stacks. Macro command executes or reverses child commands. Queue defers
execution until `Run`.

## 5. New problems

Commands require state snapshots or inverse operations. Macro reversal must follow reverse
order. Queues need failure and retry policy.

## 6. When to use

Use Command for undo/redo, queued work, macros, or decoupled invocations.

## 7. When not

Avoid for a direct stateless operation with no history or scheduling.

## 8. Decide

Use an interface and invoker if one or more lifecycle features are needed.

## 9. Confused with

Command differs from Strategy: Command represents a request and undo, while Strategy chooses
an algorithm.

## 10. Examples

Editor undo stacks, task schedulers, UI actions, and job queues use command concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/command_pattern/without_command_pattern/main.cs
dotnet run --file behavioral_patterns/command_pattern/with_command_pattern/main.cs
```

## 12. Practice

Add DeleteCommand and undo to restore deleted text.

**How does undo differ from retry?** Undo reverses state; retry executes an operation again.

**How can macros undo?** Reverse child undo order.

**Why clear redo on execute?** A new edit invalidates the old future branch.
