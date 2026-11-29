# VAS - Visual Architecture Studio

Profesionální platforma pro architekturu a vývoj softwaru, která umožňuje navrhovat, analyzovat, validovat a generovat zdrojový kód prostřednictvím jednotného vizuálního modelovacího prostředí.

## Účel tohoto repozitáře

Tento repozitář obsahuje **základní strukturu projektu a infrastrukturu** platformy VAS implementovanou v C# / .NET. Vše vychází z dokumentace ve složce `docs/`, konkrétně z `000_Orchestrator.md` a souvisejících specifikací (IR, Command System, Governance, Events, Storage, CCL atd.).

## Struktura solutionu

```
VAS.sln
├── src/
│   ├── VAS.Core/                 # Identity, EntityBase, Result/ValidationResult
│   ├── VAS.IR/                   # Interní reprezentace: Project, Module, Artifact, Symbol, Node, ...
│   ├── VAS.Commands/             # Command, CommandBus, Transaction, CommandResult
│   ├── VAS.Governance/           # IRule, IRuleEngine, RuleEngine, RuleSeverity
│   ├── VAS.Events/               # IEvent, IEventBus, EventBus, EventBase
│   ├── VAS.Storage/              # IStorage, IVpfStorage, VpfStorage (VPF formát)
│   ├── VAS.Runtime/              # IRuntimeContext, RuntimeContext, IRuntimeIR, RuntimeIR
│   ├── VAS.CCL/                  # CclParser, CclEngine, CclCommand (textová brána nad IR)
│   ├── VAS.Dependency/           # IDependencyEngine, DependencyGraph
│   ├── VAS.Compiler/             # ICompiler, CompilerResult
│   ├── VAS.Import/               # IImporter, ImportResult
│   ├── VAS.Plugins/              # IPlugin, IPluginHost
│   └── VAS.Workspace/            # IWorkspace, IView
└── tests/
    ├── VAS.Core.Tests/           # Unit testy pro Core (Entity, Identity)
    ├── VAS.IR.Tests/             # Unit testy pro IR (Project, Module, Artifact)
    └── VAS.Commands.Tests/       # Unit testy pro Command Bus
```

## Klíčové architektonické principy (z docs/)

1. **IR je jediný source of truth** — Zdrojový kód je jen projekce Interní Reprezentace.
2. **Command System je jediný vstup pro modifikace** — Žádný subsystém nemůže měnit IR přímo.
3. **Governance předchází perzistenci** — Každá změna je validována před zápisem.
4. **Eventy propojují subsystémy** — Asynchronní komunikace bez přímých závislostí.
5. **Plugin-first architektura** — Jádro je minimální, funkcionalita se přidává skrze pluginy.
6. **CCL (Command Core Layer)** — Textová/SQL-like brána nad IR pro skriptování a automatizaci.

## Sestavení a spuštění

Po instalaci .NET SDK (net8.0):

```powershell
# Obnovení balíčků
dotnet restore

# Sestavení solutionu
dotnet build

# Spuštění testů
dotnet test
```

## Dokumentace

Veškerá specifikace je ve složce `docs/`:
- `000_Orchestrator.md` — Hlavní navigační bod a sledovač pokroku
- `04_Internal_Representation.md` — Interní reprezentace (IR)
- `20_Command_System.md` — Command System
- `28_Command_Core_Layer.md` — CCL textová vrstva
- `29_Subsystem_Integration.md` — Mezisystémové smlouvy

## Licence

Interní projekt — VAS platforma.