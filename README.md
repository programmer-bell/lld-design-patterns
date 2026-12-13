# Low Level Design Patterns in C#

A pattern-by-pattern C# learning repository for Low Level Design (LLD). Each pattern contains
two small file-based applications:

- `without_<pattern>_pattern/main.cs` - a reasonable first implementation without the pattern
- `with_<pattern>_pattern/main.cs` - the same scenario with the pattern and its variants
- `notes.md` - the problem, trade-offs, walkthrough, and practice questions

## How to run

No project or solution file is needed. Run each example from the repository root:

```bash
dotnet run --file <path-to>/main.cs
```

For example:

```bash
dotnet run --file creational_patterns/factory_pattern/without_factory_pattern/main.cs
dotnet run --file creational_patterns/factory_pattern/with_factory_pattern/main.cs
```

## Pattern checklist

### Creational

- [x] [Factory](creational_patterns/factory_pattern/notes.md) - notification sender
- [x] [Singleton](creational_patterns/singleton_pattern/notes.md) - app configuration
- [x] [Builder](creational_patterns/builder_pattern/notes.md) - HTTP request
- [x] [Prototype](creational_patterns/prototype_pattern/notes.md) - game enemy spawning
- [x] [Abstract Factory](creational_patterns/abstract_factory_pattern/notes.md) - cross-platform UI kit

### Structural

- [x] [Adapter](structural_patterns/adapter_pattern/notes.md) - third-party payment gateway
- [x] [Decorator](structural_patterns/decorator_pattern/notes.md) - coffee order or data stream
- [x] [Facade](structural_patterns/facade_pattern/notes.md) - home theater or order checkout
- [x] [Proxy](structural_patterns/proxy_pattern/notes.md) - image/document loading
- [x] [Composite](structural_patterns/composite_pattern/notes.md) - file system
- [x] [Flyweight](structural_patterns/flyweight_pattern/notes.md) - text editor characters
- [x] [Bridge](structural_patterns/bridge_pattern/notes.md) - remote control and devices
- [x] [Null Object](structural_patterns/null_object_pattern/notes.md) - logger

### Behavioral

- [x] [Strategy](behavioral_patterns/strategy_pattern/notes.md) - payment or discount calculation
- [x] [Observer](behavioral_patterns/observer_pattern/notes.md) - stock price alerts
- [x] [Iterator](behavioral_patterns/iterator_pattern/notes.md) - playlist
- [x] [State](behavioral_patterns/state_pattern/notes.md) - vending machine
- [x] [Command](behavioral_patterns/command_pattern/notes.md) - text editor
- [x] [Visitor](behavioral_patterns/visitor_pattern/notes.md) - shapes or tax calculation
- [x] [Mediator](behavioral_patterns/mediator_pattern/notes.md) - chat room
- [x] [Interpreter](behavioral_patterns/interpreter_pattern/notes.md) - boolean or arithmetic rules
- [x] [Memento](behavioral_patterns/memento_pattern/notes.md) - editor snapshots
- [x] [Template Method](behavioral_patterns/template_method_pattern/notes.md) - data export pipeline
- [x] [Chain of Responsibility](behavioral_patterns/chain_of_responsibility_pattern/notes.md) - support ticket escalation