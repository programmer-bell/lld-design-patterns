# State Pattern

## 1. The problem

A vending machine behaves differently after idle, money inserted, and item selected. The machine
must accept only valid actions and move to known next states.

## 2. Why naive code fails

The naive switch/if design spreads transitions across methods. A sold-out or maintenance state
requires editing every action and risks inconsistent branches.

## 3. How the pattern solves it

State delegates each action to the current state object or transition table.

```mermaid
classDiagram
    class IVendingState
    class IdleState
    class HasMoneyState
    class SelectedState
    class StateVendingMachine
    IVendingState <|.. IdleState
    IVendingState <|.. HasMoneyState
    IVendingState <|.. SelectedState
    StateVendingMachine o--> IVendingState
```

## 4. Walkthrough

State classes own transitions, while the context-centered variant keeps transitions in one class.

## 5. Variants

Transitions in state classes improve state locality. Transitions in context provide one transition
table and simpler state classes.

## 6. New problems

State objects add classes or tables. External state and entry/exit hooks add complexity.

## 7. When to use

Use State when behavior and valid actions depend on lifecycle state.

## 8. When not

Use a simple enum switch for a few conditions that do not grow.

## 9. Decide

Choose state classes for many state-specific behaviors; choose context transitions for few states.

## 10. Confusion

State differs from Strategy: State transitions happen internally and strategies are selected
algorithms.

## 11. Examples

Workflow engines, UI controls, connection states, and game AI state machines use State concepts.

## 12. Run

```bash
dotnet run --file behavioral_patterns/state_pattern/without_state_pattern/main.cs
dotnet run --file behavioral_patterns/state_pattern/with_state_pattern/main.cs
```

## 13. Practice

Add sold-out state and verify it rejects coin insertion and dispensing.

**Who chooses the next state?** Either the state object or a context transition table.

**How does State differ from enum switch?** It moves state-specific behavior into polymorphic units.

**Is State useful for UI controls?** Yes for enabled, disabled, loading, and error behavior.
