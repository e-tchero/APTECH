# Structural Execution Trace: Enterprise Dynamic Plugin Orchestrator

## 1. Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────┐
│                     REPORTING SYSTEM FACADE                             │
│                    (Simplified Entry Point)                             │
│                                                                         │
│  GenerateEnhancedReport(string reportType, bool encrypt, bool watermark)│
└────────────────────────────┬────────────────────────────────────────────┘
                             │
              ┌──────────────┼──────────────┐
              ▼              ▼              ▼
┌─────────────────────┐ ┌──────────┐ ┌──────────────┐
│   REFLECTION ENGINE │ │ FACTORY  │ │  DECORATORS   │
│   (Runtime Scan)    │ │(Strategy)│ │  (Wrapping)   │
└─────────────────────┘ └──────────┘ └──────────────┘
              │              │              │
              ▼              ▼              ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                        IReportGenerator Interface                        │
│                                                                         │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐         │
│  │ SalesReport      │  │ InventoryReport  │  │ UserReport       │         │
│  │ Generator        │  │ Generator        │  │ Generator        │         │
│  │ [ReportMetadata] │  │ [ReportMetadata] │  │ [ReportMetadata] │         │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘         │
└─────────────────────────────────────────────────────────────────────────┘
                                      │
                                      ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                        AUDIT LOG (Singleton)                             │
│                    Thread-safe execution tracking                        │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## 2. Reflection Engine — Runtime Plugin Discovery

### How It Works

The `ReflectionEngine.DiscoverReportGenerators()` method performs a complete runtime scan:

1. **Assembly Acquisition**: Obtains the entry assembly via `Assembly.GetEntryAssembly()`, falling back to `Assembly.GetCallingAssembly()`.

2. **Type Enumeration**: Iterates over all types in the assembly using `assembly.GetTypes()`.

3. **Filtering Pipeline**:
   ```
   All Types in Assembly
       │
       ▼
   Skip if type.IsAbstract || type.IsInterface
       │
       ▼
   Keep if typeof(IReportGenerator).IsAssignableFrom(type)
       │
       ▼
   Keep if type.GetCustomAttribute<ReportMetadataAttribute>() != null
       │
       ▼
   Add to Dictionary<Name, Type>
   ```

4. **Registration**: Each discovered type is registered into a `Dictionary<string, Type>` keyed by the `[ReportMetadata]` `Name` property (case-insensitive). Duplicate names produce a warning and the first registration is kept.

### Discovered Plugins

| Report Name      | Version | Class                      | Metadata                          |
|------------------|---------|----------------------------|-----------------------------------|
| `SalesReport`    | 1.0.0   | `SalesReportGenerator`     | [ReportMetadata("SalesReport", "1.0.0")]    |
| `InventoryReport`| 1.2.0   | `InventoryReportGenerator` | [ReportMetadata("InventoryReport", "1.2.0")]|
| `UserReport`     | 2.1.0   | `UserReportGenerator`      | [ReportMetadata("UserReport", "2.1.0")]     |

### Custom Attribute Definition

```csharp
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class ReportMetadataAttribute : Attribute
{
    public string Name { get; }
    public string Version { get; }
    public ReportMetadataAttribute(string name, string version) { ... }
}
```

---

## 3. Design Pattern Interaction Boundaries

### 3.1 Strategy Pattern Boundary

**Participants:**
- **Strategy Interface**: `IReportGenerator` — defines `Generate()` and `ReportType`
- **Concrete Strategies**: `SalesReportGenerator`, `InventoryReportGenerator`, `UserReportGenerator`

**Boundary**: The `ReportFactory` selects and instantiates the correct concrete strategy. The caller (via Facade) is unaware of which concrete class is used — it only depends on `IReportGenerator`.

```
┌────────┐     CreateReport()     ┌──────────────────┐
│ Client │ ───────────────────►   │ ReportFactory    │
│        │                       │  (Context)        │
│        │ ◄──────────────────── │  ▼                │
└────────┘     IReportGenerator  │ Chooses Strategy  │
                                  │ via reflection    │
                                  └──────────────────┘
```

### 3.2 Factory Pattern Boundary

**Participants:**
- **Factory**: `ReportFactory` — encapsulates object creation logic
- **Products**: Types implementing `IReportGenerator`

**Boundary**: The Factory is the **only** place where `Activator.CreateInstance()` is called. All client code requests generators through `CreateReport(string reportType)`, never via `new`.

```csharp
// Factory method (simplified)
public IReportGenerator CreateReport(string reportType)
{
    var type = _reportTypes[reportType];  // discovered by Reflection
    return Activator.CreateInstance(type) as IReportGenerator;
}
```

### 3.3 Decorator Pattern Boundary

**Participants:**
- **Component**: `IReportGenerator`
- **Concrete Component**: Any report generator (e.g., `SalesReportGenerator`)
- **Base Decorator**: `ReportDecoratorBase` — holds reference to wrapped `IReportGenerator`
- **Concrete Decorators**: `PDFWatermarkDecorator`, `AESEncryptionDecorator`

**Boundary**: Decorators wrap the same `IReportGenerator` interface. Multiple decorators can be stacked. The client only sees the outermost decorator.

```
Client
  │
  ▼
AESEncryptionDecorator         (outermost)
  │
  ▼
PDFWatermarkDecorator          (inner)
  │
  ▼
SalesReportGenerator           (concrete component)
```

**Composition rules in Facade**:
```csharp
// Watermark applied first (inner), Encryption applied second (outer)
if (watermark) generator = new PDFWatermarkDecorator(generator);
if (encrypt)   generator = new AESEncryptionDecorator(generator);
```

### 3.4 Facade Pattern Boundary

**Participants:**
- **Facade**: `ReportingSystemFacade`
- **Subsystems**: `ReflectionEngine`, `ReportFactory`, decorators, `AuditLog`

**Boundary**: The Facade exposes exactly **one public method**: `GenerateEnhancedReport(string reportType, bool encrypt, bool watermark)`. All subsystem interactions are hidden.

```csharp
// Lifecycle orchestration inside GenerateEnhancedReport():
// 1. Factory discovers types (ReflectionEngine called within constructor)
// 2. Factory.CreateReport() instantiates the strategy
// 3. Optional decorators wrap the generator
// 4. generator.Generate() executes
// 5. Result is logged to AuditLog singleton
```

### 3.5 Singleton Pattern Boundary

**Participants:**
- **Singleton**: `AuditLog` — single instance accessible via `AuditLog.Instance`

**Boundary**: `Lazy<T>` with `LazyThreadSafetyMode.ExecutionAndPublication` ensures:
- **Thread-safe initialization** — only one thread creates the instance
- **Lazy initialization** — instance created on first access
- **No locking overhead** after initialization

```csharp
public sealed class AuditLog
{
    private static readonly Lazy<AuditLog> _instance = 
        new(() => new AuditLog(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static AuditLog Instance => _instance.Value;

    private AuditLog() { }  // Private constructor
}
```

**Thread-safe concurrent collection**: Uses `ConcurrentBag<AuditEntry>` with explicit `lock` for enumeration consistency.

---

## 4. Complete Execution Flow (Request to Response)

```
User Input: "SalesReport", encrypt=true, watermark=true
                │
                ▼
┌──────────────────────────────────────────────────────────────────────┐
│  ReportingSystemFacade.GenerateEnhancedReport(reportType, encrypt, watermark)   │
└──────────────────────────────────────────────────────────────────────┘
                │
    ┌───────────┼───────────┐
    ▼           ▼           ▼
┌────────┐ ┌────────┐ ┌──────────────────┐
│ Start  │ │Factory │ │ CreateReport()   │
│ Timer  │ │ Init   │ │ → Reflection     │
│(Stopw.)│ │(discov)│ │ → SalesReportGen │
└────────┘ └────────┘ └──────────────────┘
                │           │
                ▼           ▼
┌──────────────────────────────────────────────────────────────────────┐
│ Decorator Stacking:                                                  │
│                                                                      │
│  new AESEncryptionDecorator(                                         │
│    new PDFWatermarkDecorator(                                        │
│      salesReportGenerator                                            │
│    )                                                                 │
│  )                                                                   │
└──────────────────────────────────────────────────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────────────────────────────────┐
│ Execution:  aesDecorator.Generate()                                  │
│  1. AESEncryptionDecorator.Generate()                                │
│     → Prepends encryption header                                     │
│     → Calls inner.Generate()                                         │
│  2. PDFWatermarkDecorator.Generate()                                 │
│     → Calls inner.Generate()                                         │
│  3. SalesReportGenerator.Generate()                                  │
│     → Returns formatted sales data                                   │
│  4. PDFWatermarkDecorator appends watermark footer                   │
│  5. AESEncryptionDecorator appends encryption footer                 │
└──────────────────────────────────────────────────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────────────────────────────────┐
│ Audit Log:  RecordSuccess(SalesReport, 15ms, "PDFWatermark, AESEncryption") │
│             → Thread-safe ConcurrentBag.Add()                       │
└──────────────────────────────────────────────────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────────────────────────────────┐
│ Return:  Full enhanced report string to caller                      │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 5. Audit Log Data Model

```csharp
AuditEntry {
    DateTime Timestamp    // UTC time of completion
    string   ReportType   // e.g., "SalesReport"
    bool     Success      // true = success, false = failure
    long     ElapsedMs    // Execution time in milliseconds
    string   Decorators   // "PDFWatermark, AESEncryption" or "None"
    string?  ErrorMessage // null on success, error text on failure
}
```

### Example Audit Output

```
╔══════════════════════════════════════════════════════════════════════╗
║                    AUDIT LOG SUMMARY                               ║
╠══════════════════════════════════════════════════════════════════════╣
║  Total Operations : 10                                                 ║
║  Successful       : 9                                                  ║
║  Failed           : 1                                                  ║
╠══════════════════════════════════════════════════════════════════════╣
║  [10:13:10] ✅ SUCCESS | SalesReport        |     15ms                ║
║  [10:13:10] ✅ SUCCESS | InventoryReport    |      5ms                ║
║  [10:13:10] ❌ FAILED  | InvalidReport      |      0ms                ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 6. Design Pattern Compliance Matrix

| Pattern        | Requirement                                    | Implementation                                      | Verified |
|----------------|------------------------------------------------|-----------------------------------------------------|----------|
| **Reflection** | Scan runtime for IReportGenerator + attribute | `ReflectionEngine.DiscoverReportGenerators()`       | ✅       |
| **Strategy**   | Polymorphic report generation behavior        | `IReportGenerator` interface with 3 implementations | ✅       |
| **Factory**    | Dynamic mapping & instantiation by user input | `ReportFactory.CreateReport(string)`                | ✅       |
| **Decorator**  | PDFWatermark appends watermark metadata       | `PDFWatermarkDecorator`                             | ✅       |
| **Decorator**  | AESEncryption appends encryption headers      | `AESEncryptionDecorator`                            | ✅       |
| **Facade**     | Single method wrapping full lifecycle         | `ReportingSystemFacade.GenerateEnhancedReport()`    | ✅       |
| **Singleton**  | Thread-safe, private ctor, global access      | `AuditLog` with `Lazy<T>`                           | ✅       |

---

## 7. Error Handling & Boundary Conditions

| Scenario                              | Behavior                                                       |
|---------------------------------------|----------------------------------------------------------------|
| Unknown report type                   | `ArgumentException` with available types listed                |
| Null/empty reportType                 | `ArgumentException` thrown in Factory                          |
| Missing parameterless constructor     | `InvalidOperationException` with descriptive message           |
| Decorator wrapping of null generator  | `ArgumentNullException` thrown in `ReportDecoratorBase`        |
| Concurrent access to AuditLog         | Thread-safe via `Lazy<T>` + `ConcurrentBag` + explicit locking |
| Console not available (CI/redirect)   | `ReadKey` exception silently caught, application exits cleanly |

---
*Document generated: 2026-07-30*
*Enterprise Dynamic Plugin Orchestrator — Architectural Challenge Submission*
