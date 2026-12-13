# Interpreter Pattern

## 1. The problem

An application evaluates arithmetic rules with variables, operators, and parentheses.

## 2. Why naive code fails

String splitting does not represent precedence or nested expression trees and becomes grammar-
specific as operators grow.

## 3. How it solves it

Interpreter represents grammar terms as expression objects that evaluate against a context.

```mermaid
classDiagram
    class IExpression {
        <<interface>>
        +Interpret(ExpressionContext) int
    }
    class NumberExpression
    class VariableExpression
    class AddExpression
    class MultiplyExpression
    class ExpressionContext
    IExpression <|.. NumberExpression
    IExpression <|.. VariableExpression
    IExpression <|.. AddExpression
    IExpression <|.. MultiplyExpression
    AddExpression o--> IExpression
    MultiplyExpression o--> IExpression
```

## 4. Variants

Expression trees can evaluate numbers or booleans through context-aware terminal and composite
expressions.

## 5. New problems

Interpreters add many classes and do not provide full parsing, optimization, or error recovery.

## 6. When to use

Use for small domain languages or configuration expressions.

## 7. When not

Use a parser library or normal C# logic for large grammars and performance-critical languages.

## 8. Decide

Choose Interpreter for a small, stable grammar and reusable expression objects.

## 9. Confusion

Interpreter differs from Visitor: Interpreter evaluates expression nodes, while Visitor adds
operations across a stable object structure.

## 10. Examples

Regex engines, spreadsheet formulas, query languages, and rule engines use interpreter concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/interpreter_pattern/without_interpreter_pattern/main.cs
dotnet run --file behavioral_patterns/interpreter_pattern/with_interpreter_pattern/main.cs
```

## 12. Practice

Add division and subtraction expressions.

**What is context?** Shared variable or environment state for interpreting expressions.

**What is an expression tree?** A recursive object structure of terminal and composite expressions.

**Why is a parser often separate?** Parsing and interpretation solve different grammar concerns.
