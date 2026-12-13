# Mediator Pattern

## 1. The problem

Chat users should exchange messages without keeping direct lists of every peer. Membership,
presence, and private rooms should live in one communication coordinator.

## 2. Why naive code fails

Direct peer lists couple every user to every peer and require membership updates in two places.

## 3. How it solves it

Mediator receives participant messages and coordinates communication.

```mermaid
classDiagram
    class IChatMediator
    class IChatParticipant
    class ChatRoom
    class MediatedChatUser
    IChatMediator <|.. ChatRoom
    IChatParticipant <|.. MediatedChatUser
    MediatedChatUser --> IChatMediator
    ChatRoom o--> IChatParticipant
```

## 4. Variants

Interface mediator uses explicit register and broadcast operations. Event-based mediator exposes
one event that subscribers handle.

## 5. New problems

The mediator can become a coordinator with too much domain logic. Event subscriptions need
unsubscribe lifecycles.

## 6. When to use

Use when many objects communicate through changing relationships.

## 7. When not

Use direct calls for a single stable relationship or a small set of peers.

## 8. Decide

Use explicit mediator interfaces for testable routing; events for loose notification fan-out.

## 9. Confusion

Mediator differs from Observer: Mediator coordinates bidirectional colleague interactions,
while Observer publishes subject state.

## 10. Examples

Chat rooms, UI dialog coordinators, and workflow hubs use mediation concepts.

## 11. Run

```bash
dotnet run --file behavioral_patterns/mediator_pattern/without_mediator_pattern/main.cs
dotnet run --file behavioral_patterns/mediator_pattern/with_mediator_pattern/main.cs
```

## 12. Practice

Add private room registration and ensure users outside the room receive no message.

**What does a mediator centralize?** Routing and coordination among colleagues.

**Can events implement Mediator?** Yes when the event hub routes notifications.

**What is the mediator trap?** A mediator that contains too much domain logic.
