# Template Method Pattern

## 1. The problem

CSV and JSON exports share validate, write, and notify phases but differ in row formatting.

## 2. Why naive code fails

Duplicated pipelines copy the order and notifications, allowing one exporter to omit validation
or notify in a different place.

## 3. How it solves it

Template Method fixes a pipeline in a base class while subclasses implement abstract steps and
hooks.

```mermaid
classDiagram
    class DataExporter {
        +Export()
        #Validate()
        #WriteHeader()
        #WriteRow()
        #WriteFooter()
        #Notify()
    }
    class CsvExporter
    class JsonExporter
    DataExporter <|-- CsvExporter
    DataExporter <|-- JsonExporter
```

## 4. Variants

Abstract steps are required. Hooks provide optional behavior. Delegate alternative passes write
and notify functions into one pipeline.

## 5. New problems

Inheritance couples exporters to the base pipeline. Hooks may hide optional behavior.

## 6. When to use

Use for stable pipelines with varying steps.

## 7. When not

Use Strategy or delegates when the whole algorithm is interchangeable.

## 8. Decide

Choose abstract steps for stable inheritance; choose delegates for small local variations.

## 9. Confusion

Template Method differs from Strategy: Template fixes the algorithm skeleton, while Strategy
swaps the full algorithm.

## 10. Examples

Test frameworks, ASP.NET Core middleware pipelines, and serializers use template-style steps.

## 11. Run

```bash
dotnet run --file behavioral_patterns/template_method_pattern/without_template_method_pattern/main.cs
dotnet run --file behavioral_patterns/template_method_pattern/with_template_method_pattern/main.cs
```

## 12. Practice

Add XML exporter and an optional footer hook.

**What is a hook?** An optional overridable step with a default implementation.

**What is a delegate alternative?** A pipeline accepting functions for varying phases.

**How does Template differ from inheritance?** The base owns control flow and subclasses fill
steps.
