# Proxy Pattern

## 1. The problem: a concrete story

A document viewer loads reports from disk. Loading can be expensive, restricted documents
must reject unauthorized roles, repeated requests should reuse content, and access should be
audited. These concerns should not force every caller to duplicate disk, security, cache, or
logging code.

## 2. Why the naive solution fails

In [without_proxy_pattern/main.cs](./without_proxy_pattern/main.cs), `DocumentLoader` always
loads immediately and immediately permits every caller. Repeated loads read disk again, and
no access event is recorded. Adding security or caching to every caller would duplicate policy
and make future callers inconsistent.

## 3. How the pattern solves it

The **Proxy** pattern provides another object with the same interface as a real subject.
The proxy controls or adds behavior around access to that subject.

```mermaid
classDiagram
    class IDocument {
        <<interface>>
        +Load() string
    }
    class RealDocument {
        +Load() string
    }
    class VirtualDocumentProxy
    class ProtectionDocumentProxy
    class CachingDocumentProxy
    class LoggingDocumentProxy

    IDocument <|.. RealDocument
    IDocument <|.. VirtualDocumentProxy
    IDocument <|.. ProtectionDocumentProxy
    IDocument <|.. CachingDocumentProxy
    IDocument <|.. LoggingDocumentProxy
    VirtualDocumentProxy o--> RealDocument
    ProtectionDocumentProxy o--> IDocument
    CachingDocumentProxy o--> IDocument
    LoggingDocumentProxy o--> IDocument
```

## 4. Walkthrough of the with code

[with_proxy_pattern/main.cs](./with_proxy_pattern/main.cs) starts with `IDocument` and
`RealDocument`. The virtual proxy delays construction until first load. The protection proxy
checks role access before delegation. The caching proxy stores loaded content and reports cache
hits. The logging proxy writes start and completion audit messages.

The proxies retain the subject interface, so client code can call `Load()` without provider-
specific branches.

## 5. Variants

### Virtual Proxy

- **Problem solved:** Avoids creating or loading an expensive subject until access requires it.
- **Cost:** The proxy must handle first-load synchronization and may delay failure.
- **Choose it:** Construction or loading is expensive and not every subject reference is used.

### Protection Proxy

- **Problem solved:** Checks caller rights before forwarding a request.
- **Cost:** It introduces authorization policy and can hide the real denial location.
- **Choose it:** One subject should enforce role or permission checks for selected operations.

### Caching Proxy

- **Problem solved:** Reuses prior results and avoids duplicate expensive loads.
- **Cost:** Cache invalidation and stale content become new correctness concerns.
- **Choose it:** Results are stable or invalidation is defined and repeated reads dominate.

### Logging Proxy

- **Problem solved:** Adds an audit or timing trail around calls.
- **Cost:** Logging every call can affect performance and expose sensitive data.
- **Choose it:** Operations need observability, metrics, or audit records across subjects.

## 6. New problems this solution introduces

Proxies add an extra object and delegation path. Multiple proxies can form unclear chains.
Caching may return stale content. Protection policy can be duplicated outside or bypassed by
direct access to the real subject. Virtual initialization can introduce thread-safety bugs.
Logging can leak identifiers or payloads.

## 7. When to use it

Use Proxy when the same subject interface needs lazy creation, access control, caching,
logging, remote transport, or lifecycle control around a real implementation.

## 8. When NOT to use it, and the simpler alternative

Do not use Proxy for a simple, local, always-needed object with no extra access policy. Use
direct calls or one explicit service method. An extra cache or authorization helper is simpler
than a proxy if no shared interface or substitution is needed.

## 9. How to decide

1. Should callers use the same interface as the real subject?
2. If no, use a service, adapter, or direct API instead.
3. What extra behavior surrounds access: laziness, authorization, caching, or observability?
4. Add one narrow proxy for that concern and compose it with others only when needed.

## 10. Commonly confused with

Proxy differs from **Decorator**: both wrap, but Proxy controls access to the subject while
Decorator adds responsibilities to a component. It differs from **Adapter**: Adapter changes
interface, while Proxy generally preserves it. It differs from **Facade**: Proxy represents
one subject, while Facade simplifies a subsystem.

## 11. Real examples in .NET

You can find Proxy-like behavior in .NET:

- `HttpMessageHandler` decorators and delegating handlers wrap an HTTP subject for logging,
  caching, authentication, and retries.
- `TransparentProxy` is a remoting-style concept and is less common in modern .NET than explicit
  service and handler proxies.
- `Lazy<T>` provides virtual/lazy access to an underlying value and is a simple proxy-like
  mechanism when no interface wrapper is needed.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/proxy_pattern/without_proxy_pattern/main.cs
dotnet run --file structural_patterns/proxy_pattern/with_proxy_pattern/main.cs
```

Both programs cover the annual report and payroll documents. The with_ program separately
demonstrates lazy loading, protection, caching, and logging.

## 13. Practice exercise

Combine caching and protection proxies. Verify that denied users do not populate the cache,
and cache hits still require authorization before returning content.

## Interview questions

**How does Proxy differ from Decorator?**

Proxy controls or manages access to a real subject. Decorator adds optional behavior around a
component while preserving and extending its interface.

**Why use a virtual proxy?**

It defers expensive creation or loading until an operation actually needs the real subject.

**What is the biggest caching proxy risk?**

Returning stale content. Cache keys and invalidation rules must match the subject's freshness
requirements.
