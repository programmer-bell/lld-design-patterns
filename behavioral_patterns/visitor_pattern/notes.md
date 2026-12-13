# Visitor Pattern

## 1. The problem

A tax operation must run across circle and rectangle types. Adding export or perimeter operations
should not require duplicating type tests in every caller.

## 2. Why naive code fails

The naive calculator uses shape type switches. Every new shape or operation repeats type knowledge.

## 3. How it solves it

Visitor puts a new operation in visitor methods. Double dispatch lets `shape.Accept(visitor)` select
both the concrete shape and visitor operation.

```mermaid
classDiagram
    class IShapeVisitor {
        <<interface>>
        +VisitCircle(...)
        +VisitRectangle(...)
    }
    class IVisitableShape {
        <<interface>>
        +Accept(IShapeVisitor)
    }
    class TaxVisitor
    class VisitableCircle
    class VisitableRectangle
    IShapeVisitor <|.. TaxVisitor
    IVisitableShape <|.. VisitableCircle
    IVisitableShape <|.. VisitableRectangle
    IVisitableShape --> IShapeVisitor
```

## 4. Variants

Double dispatch uses `Accept` and overload-like visitor methods. C# pattern matching provides
closed-type switch operations in one expression.

## 5. New problems

Classic Visitor makes adding a shape change every visitor interface. Cyclic dependencies and
private state access can complicate APIs.

## 6. When to use

Use when operations vary across a stable object structure.

## 7. When not

Use virtual methods or pattern matching for small or frequently changing shape hierarchies.

## 8. Decide

Choose Visitor for stable types and many operations; choose pattern matching for C# code with
closed types and simple operations.

## 9. Confusion

Visitor differs from Strategy: Strategy replaces one algorithm, while Visitor adds operations to
many object types.

## 10. Examples

Compiler syntax trees, serializers, and tax/export visitors use these concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/visitor_pattern/without_visitor_pattern/main.cs
dotnet run --file behavioral_patterns/visitor_pattern/with_visitor_pattern/main.cs
```

## 12. Practice

Add perimeter and SVG visitors.

**What is double dispatch?** Shape and visitor types are both resolved dynamically.

**Why is pattern matching sometimes simpler?** C# can inspect a closed hierarchy without Accept
methods.

**What is Visitor's weak point?** Adding a new concrete shape changes every visitor.
