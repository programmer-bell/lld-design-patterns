# Composite Pattern

## 1. The problem: a concrete story

A file browser must render files and folders and measure folder size. A folder contains files
and other folders, so the browser should treat a file or folder as a node while recursively
traversing directory trees.

## 2. Why the naive solution fails

In [without_composite_pattern/main.cs](./without_composite_pattern/main.cs), callers have
separate `FileEntry` and `FolderEntry` types and manually recurse. Adding a new operation means
writing file/folder branches again. Deep folder levels require more nested loops.

## 3. How the pattern solves it

The **Composite** pattern defines one abstraction for leaf and container objects. A leaf holds
real data, while a composite holds other components and delegates recursive operations.

```mermaid
classDiagram
    class ITransparentEntry {
        <<interface>>
        +Name
        +Children
        +GetSize()
        +Add(entry)
        +Remove(entry)
    }
    class TransparentFile
    class TransparentFolder
    class SafeEntry {
        <<abstract>>
        +Name
        +GetSize()
    }
    class SafeFile
    class SafeFolder {
        +Add(entry)
        +Remove(entry)
    }

    ITransparentEntry <|.. TransparentFile
    ITransparentEntry <|.. TransparentFolder
    TransparentFolder o--> ITransparentEntry
    SafeEntry <|-- SafeFile
    SafeEntry <|-- SafeFolder
    SafeFolder o--> SafeEntry
```

## 4. Walkthrough of the with code

[with_composite_pattern/main.cs](./with_composite_pattern/main.cs) shows both designs.
Transparent files and folders expose `Children`, `Add`, `Remove`, and `GetSize`. The leaf throws
for child operations because adding to a file is invalid.

Safe design exposes only `Name` and `GetSize` on `SafeEntry`. `SafeFolder` alone adds
`Children`, `Add`, and `Remove`. A caller that needs child operations first checks or casts to
`SafeFolder`, preventing files from exposing folder methods.

## 5. Variants

### Transparent Design

- **Problem solved:** Gives every leaf and composite the same interface for uniform recursion.
- **Cost:** Files expose operations that may throw or be unsupported.
- **Choose it:** Uniform polymorphism is more valuable than compile-time prevention of invalid
  child operations.

### Safe Design

- **Problem solved:** Exposes child operations only on containers.
- **Cost:** Callers need type checks or casts for container operations.
- **Choose it:** Type safety should prevent file-child operations in application code.

## 6. New problems this solution introduces

Composite trees can become deeply nested or cyclical. Transparent leaf methods may throw.
Safe design uses type checks for container-only behavior. Recursive operations can be expensive
and cache invalidation can become tricky when a child changes. Very general interfaces can grow
many unsupported methods.

## 7. When to use it

Use Composite for recursive part-whole structures such as file systems, UI trees, organization
hierarchies, or menus where leaves and groups share operations.

## 8. When NOT to use it, and the simpler alternative

Do not use Composite for flat lists or shallow structures with no shared operations. Use separate
classes or a record plus collection if callers always handle files and folders differently.

## 9. How to decide

1. Is the structure recursive and does it contain individual and container nodes?
2. If no, use a simple collection or separate types.
3. Must every node expose child operations uniformly? Choose transparent design.
4. Must invalid file-child operations be unavailable at compile time? Choose safe design.

## 10. Commonly confused with

Composite differs from **Decorator**: both can use recursive links, but Composite represents
many children in a part-whole tree, while Decorator wraps one component. It differs from
**Chain of Responsibility**: chain passes one request along siblings, while Composite delegates
an operation across a hierarchy. It differs from **Tree data structure**: every tree is not
necessarily a Composite if nodes do not share polymorphic component operations.

## 11. Real examples in .NET

You can find Composite-like structures in .NET:

- `System.Windows.DependencyObject` and UI visual trees let containers and leaves participate
  in a hierarchy, although framework APIs are broader than a textbook Composite.
- `System.Xml.Linq.XContainer` can contain child nodes, while `XElement` and `XText` have
  node-specific roles.
- File system APIs represent entries with separate classes and queries rather than one universal
  type, so they often reflect the safe design.

## 12. How to run both programs

```bash
dotnet run --file structural_patterns/composite_pattern/without_composite_pattern/main.cs
dotnet run --file structural_patterns/composite_pattern/with_composite_pattern/main.cs
```

Both programs build `src` with README and source files plus a nested `models` folder. The with_
program prints recursive totals for both designs.

## 13. Practice exercise

Add a recursive search operation for names ending in `.cs`. Implement it in both transparent
and safe designs and compare the caller code needed for each.

## Interview questions

**What makes Composite uniform?**

Leaves and containers implement a shared component abstraction, so operations can recurse
without separate top-level branches.

**Why use safe design?**

It avoids exposing child-management operations on leaves and catches unsupported calls earlier
through the type system.

**What is the cost of transparent design?**

It can expose `Add` or `Remove` on leaves, requiring runtime exceptions or empty implementations
for operations that the leaf cannot support.
