# Abstract Factory Pattern

## 1. The problem: a concrete story

A desktop application displays a consistent control family. Windows needs rectangular buttons,
bordered text boxes, and square checkboxes. Linux needs flat buttons, inset text boxes, and
rounded checkboxes. One dialog must not accidentally combine controls from different families.

## 2. Why the naive solution fails

In [without_abstract_factory_pattern/main.cs](./without_abstract_factory_pattern/main.cs),
rendering methods construct concrete classes by platform. Adding macOS would require another
constructor in every dialog and branch in every platform-specific render method. A future
developer could use a Windows button with a Linux checkbox because those classes have no
shared family constraint.

## 3. How the pattern solves it

The **Abstract Factory** pattern defines interfaces for creating a related family of products.
One concrete factory is selected, then every product comes from that same family.

```mermaid
classDiagram
    class IUiFactory {
        <<interface>>
        +Platform
        +CreateButton() IButton
        +CreateTextBox() ITextBox
        +CreateCheckBox() ICheckBox
    }
    class WindowsUiFactory
    class LinuxUiFactory
    class IButton {
        <<interface>>
        +Render()
    }
    class ITextBox {
        <<interface>>
        +Render()
    }
    class ICheckBox {
        <<interface>>
        +Render()
    }
    class WindowsButton
    class WindowsTextBox
    class WindowsCheckBox
    class LinuxButton
    class LinuxTextBox
    class LinuxCheckBox

    IUiFactory <|.. WindowsUiFactory
    IUiFactory <|.. LinuxUiFactory
    IButton <|.. WindowsButton
    ITextBox <|.. WindowsTextBox
    ICheckBox <|.. WindowsCheckBox
    IButton <|.. LinuxButton
    ITextBox <|.. LinuxTextBox
    ICheckBox <|.. LinuxCheckBox
    WindowsUiFactory ..> WindowsButton
    WindowsUiFactory ..> WindowsTextBox
    WindowsUiFactory ..> WindowsCheckBox
    LinuxUiFactory ..> LinuxButton
    LinuxUiFactory ..> LinuxTextBox
    LinuxUiFactory ..> LinuxCheckBox
```

## 4. Walkthrough of the with code

[with_abstract_factory_pattern/main.cs](./with_abstract_factory_pattern/main.cs) creates two
families behind `IUiFactory`. `Render` receives only the factory interface and calls
`CreateButton`, `CreateTextBox`, and `CreateCheckBox`. It never names Windows or Linux product
classes.

The configuration variant turns a platform string into one factory before rendering. An unknown
platform produces an explicit error instead of silently rendering the wrong family.

## 5. Variants

### Classic Abstract Factory

- **Problem solved:** Guarantees that related products come from one consistent family.
- **Cost:** Adding a new product interface requires every concrete factory to implement it.
- **Choose it:** Products naturally form families and cross-family combinations are invalid.

### Factory selected by configuration

- **Problem solved:** Decides the family once from startup or runtime configuration.
- **Cost:** Configuration values must be validated and a central switch still maps names to
  factories.
- **Choose it:** Deployment or user configuration determines the family and application code
  should not contain platform branches.

## 6. New problems this solution introduces

The Abstract Factory interface becomes a maintenance point: adding a product forces every family
to implement it. The pattern adds several interfaces and concrete classes. A configuration
selector can hide unsupported values until startup or the first render. It does not prevent
duplicate family implementations if another factory object bypasses the interface.

## 7. When to use it

Use Abstract Factory when several kinds of related objects must be selected as a coordinated
family, or when cross-family combinations would create invalid behavior or inconsistent output.

## 8. When NOT to use it, and the simpler alternative

Do not use it for one product or for unrelated implementations. Use a simple Factory or direct
constructor if no family consistency rule exists. If adding a class would not require creating
other compatible product types, Abstract Factory is usually too large.

## 9. How to decide

1. Are several product types always required together?
2. If no, use Factory or direct construction.
3. Would mixing one family with another break behavior or the user experience? Use Abstract
   Factory.
4. Does configuration choose the family? Add a single configuration-to-factory adapter.

## 10. Commonly confused with

Abstract Factory differs from **Factory Method**: Factory Method defers creation of one product
to subclasses, while Abstract Factory creates a coordinated family. It differs from **Builder**:
Abstract Factory chooses complete compatible products, while Builder assembles one complex
object step by step. It differs from **Prototype**: Abstract Factory creates through type or
factory methods, while Prototype creates by cloning configured instances.

## 11. Real examples in .NET

You can find family-selection patterns in .NET:

- `System.Data.Common.DbProviderFactory` provides a family of database-connection operations
  through provider-specific classes.
- ASP.NET Core hosting and logging provide provider abstractions whose concrete implementations
  form platform or backend families.
- UI toolkit libraries commonly expose platform-specific controls behind interfaces, following
  the same family-coordination idea even without a single named `IUiFactory`.

## 12. How to run both programs

```bash
dotnet run --file creational_patterns/abstract_factory_pattern/without_abstract_factory_pattern/main.cs
dotnet run --file creational_patterns/abstract_factory_pattern/with_abstract_factory_pattern/main.cs
```

Both programs display Windows and Linux controls. The with_ program also reads configuration
strings and prints an unsupported-platform error.

## 13. Practice exercise

Add a macOS UI family with a capsule button, underlined text box, and ring checkbox. In the
classic factory, implement `IUiFactory`; in the configuration variant, register or switch to
`macos`. Verify that no Windows or Linux control appears in the macOS dialog.

## Interview questions

**What does Abstract Factory guarantee?**

It guarantees that products created by one factory belong to one coherent family and prevents
application code from mixing unrelated families by accident.

**How does it differ from Factory Method?**

Factory Method creates one product through an overridable method. Abstract Factory provides
multiple creation methods that produce a related product family.

**What is the main drawback?**

Adding a new product type changes the abstract factory interface and every concrete family
implementation.
