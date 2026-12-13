# Builder Pattern

## 1. The problem: a concrete story

An HTTP client creates GET and POST requests. A request has a URL, method, headers, optional
body, and timeout. Several services assemble these fields repeatedly, and a missing header or
timeout rule makes requests behave inconsistently.

## 2. Why the naive solution fails

In [without_builder_pattern/main.cs](./without_builder_pattern/main.cs), each request is a
manually initialized object. The `POST` example must remember JSON headers and the authorization
token, while every request must remember the timeout and future default headers. Adding
correlation IDs to each object initializer is repetitive and easy to forget.

## 3. How the pattern solves it

The **Builder** pattern separates construction of a complex object from the object itself. Each
step changes builder state, and `Build` validates or finalizes the product.

```mermaid
classDiagram
    class HttpRequestSnapshot
    class IHttpRequestBuilder {
        <<interface>>
        +SetMethod(string)
        +SetUrl(string)
        +AddHeader(string, string)
        +SetBody(string)
        +Build() HttpRequestSnapshot
    }
    class ClassicHttpRequestBuilder
    class HttpRequestDirector {
        +BuildGet(string)
        +BuildAuthenticatedPost(string, string, string)
    }
    class FluentHttpRequestBuilder
    class HttpRequestStepBuilder

    IHttpRequestBuilder <|.. ClassicHttpRequestBuilder
    ClassicHttpRequestBuilder <-- HttpRequestDirector
    HttpRequestSnapshot <.. IHttpRequestBuilder
    HttpRequestSnapshot <.. FluentHttpRequestBuilder
    HttpRequestSnapshot <.. HttpRequestStepBuilder
```

## 4. Walkthrough of the with code

[with_builder_pattern/main.cs](./with_builder_pattern/main.cs) defines all three variants.
`ClassicHttpRequestBuilder` follows the classic interface with a separate
`HttpRequestDirector` for named GET and authenticated POST recipes.
`FluentHttpRequestBuilder` allows readable method chaining.
`HttpRequestStepBuilder` changes the return interface after each required step, preventing a
caller from skipping URL or method setup in typed code.

Every builder calls `HttpRequestSnapshot.CreateWithDefaults`, which adds common headers and the
30-second timeout. Correlation IDs are generated for these example requests, so repeated builds
receive distinct diagnostic identifiers.

## 5. Variants

### Classic Builder with Director

- **Problem solved:** Separates construction steps and names common recipes.
- **Cost:** Interfaces and a Director add code for simple objects.
- **Choose it:** Multiple representations or named construction recipes share the same build
  steps.

### Fluent Builder

- **Problem solved:** Provides concise, readable local construction.
- **Cost:** It is easy to forget a required field unless `Build` validates it.
- **Choose it:** The object is complex but callers construct it locally and validation is enough.

### Step Builder

- **Problem solved:** Uses interfaces to expose only valid required steps.
- **Cost:** The builder and interface set grow for every required stage.
- **Choose it:** Compile-time guidance matters, and missing URL or method values would cause
  serious failures.

## 6. New problems this solution introduces

Builders add mutable state and may outlive one logical request. A fluent API can still allow
invalid combinations unless it validates at `Build`. Step Builders require many interfaces,
which may be more complex than a constructor or a set of named factory methods. Thread safety
is also a concern if the same builder is shared across threads.

## 7. When to use it

Use Builder for objects with several optional fields, repeated construction recipes, or
validation rules that depend on multiple fields. It is useful when constructor argument lists
become long or unclear.

## 8. When NOT to use it, and the simpler alternative

Do not use Builder for a small immutable record or a class with one or two required fields.
An object initializer or a named constructor is simpler. If callers only need one or two
recipes, static factory methods may be enough.

## 9. How to decide

1. Is the object small and construction self-evident? Use a constructor or object initializer.
2. Is there one complex family of request recipes? Use classic Builder and Director.
3. Do local calls need readability but not type-guided steps? Use Fluent Builder.
4. Must required steps occur in a fixed order? Use Step Builder.

## 10. Commonly confused with

Builder differs from **Factory**: Factory chooses the implementation or product category,
while Builder assembles one complex product step by step. It differs from **Prototype**:
Builder creates from construction state, while Prototype copies an existing object. It differs
from **Fluent Interface**: method chaining is a style; Builder is also a construction pattern
with accumulated state.

## 11. Real examples in .NET

You can find Builder-style APIs in .NET:

- `System.Text.StringBuilder` accumulates text with `Append` methods, though it is a mutable
  text accumulator rather than the classic object-building pattern.
- `Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(...)` and fluent host/application
  APIs assemble configuration and services.
- `System.Collections.Immutable.ImmutableArray.CreateBuilder()` exposes builder state for
  efficiently collecting values before returning an immutable collection.

## 12. How to run both programs

```bash
dotnet run --file creational_patterns/builder_pattern/without_builder_pattern/main.cs
dotnet run --file creational_patterns/builder_pattern/with_builder_pattern/main.cs
```

Both programs print GET and authenticated POST request details. The with_ program demonstrates
the three variants and includes default headers and timeout behavior.

## 13. Practice exercise

Add an optional JSON body and a required content-type header. Compare constructor validation,
Fluent Builder validation, and Step Builder compile-time stages. Explain which solution catches
the missing header earliest.

## Interview questions

**What is the role of a Director?**

The Director names and coordinates common construction sequences. Callers use it instead of
knowing every individual builder method.

**Why use a Step Builder?**

It exposes required construction stages as interfaces, so the compiler prevents skipping a
required state such as URL or method.

**How does Builder differ from an object initializer?**

An object initializer assigns properties directly and is simpler. Builder adds accumulated
construction logic, validation, and reusable recipes.
