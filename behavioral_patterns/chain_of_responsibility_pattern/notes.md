# Chain of Responsibility Pattern

## 1. The problem

Support tickets move through billing, technical, and security teams. Escalation order should be
configurable and handlers should stop when one can resolve a ticket.

## 2. Why naive code fails

A central if-else chain mixes routing and resolution. Adding fraud or compliance handlers requires
editing the central method and preserving exact escalation order.

## 3. How it solves it

Each handler decides whether to process or pass the request to the next handler.

```mermaid
classDiagram
    class TicketHandler {
        <<abstract>>
        -next
        +SetNext(TicketHandler)
        +Handle(Ticket)
        #TryHandle(Ticket)
    }
    class Tier1Handler
    class Tier2Handler
    class SecurityHandler
    TicketHandler <|-- Tier1Handler
    TicketHandler <|-- Tier2Handler
    TicketHandler <|-- SecurityHandler
    TicketHandler --> TicketHandler
```

## 4. Variants

Classic chain uses handler objects and `SetNext`. Middleware-style delegates wrap a next delegate
and either resolve or pass.

## 5. New problems

Unhandled requests need fallback behavior. Cycles and misordered handlers can lose or loop tickets.
Middleware exceptions and short-circuiting need explicit policy.

## 6. When to use

Use for ordered authorization, validation, escalation, logging, or processing pipelines.

## 7. When not

Use direct dispatch or Strategy for one fixed handler or a simple lookup.

## 8. Decide

Choose classic handlers for stateful or reusable steps; delegates for compact middleware pipelines.

## 9. Confusion

Chain differs from Decorator: decorators add behavior around components, while chain handlers
select or pass a request. It differs from Observer: every handler is ordered and may stop.

## 10. Examples

ASP.NET Core middleware, exception filters, validation pipelines, and support escalation systems
use chain concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/chain_of_responsibility_pattern/without_chain_of_responsibility_pattern/main.cs
dotnet run --file behavioral_patterns/chain_of_responsibility_pattern/with_chain_of_responsibility_pattern/main.cs
```

## 12. Practice

Add compliance escalation for severity 5 security tickets and ensure earlier tiers cannot
short-circuit it.

**What is short-circuiting?** Stopping the chain after a handler resolves or rejects a request.

**Can a chain have fallback?** Yes, but the fallback should be explicit.

**How do middleware delegates differ?** They compose nested functions around `next` rather than
object links.
