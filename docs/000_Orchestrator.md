# VAS - Dokumentační Orchestrátor

Version: 1.0
Status: Draft

---

# 1. Účel dokumentu (Purpose)

Tento dokument je hlavním **orchestrátorem** a navigačním centrem celé dokumentace platformy VAS (složka `docs/`).

Slouží jako:

- **Jednotný vstupní bod** do veškeré dokumentace VAS.
- **Katalog** všech dílčích dokumentů s jejich účelem, verzí a stavem.
- **Navigační mapa** rozdělená podle uživatelských perspektiv (Architecture, Development, Analysis, Governance, Operations, Documentation, Import, Compilation).
- **Roadmapa** rozdělená do etag (stages) s konkrétními úkoly (tasks/todo).
- **Sledovací panel** stavu dokumentace a implementace.

Každá etapa obsahuje seznam úkolů ve formě odškrtávacího seznamu, který slouží jako todo pro danou etapu. Dokument je živý — aktualizuje se spolu s pokrokem implementace a změnami v dokumentaci.

---

# 2. Jak tento dokument používat (How to Use)

| Pokud potřebujete... | Postup |
|---|---|
| Rychle najít dokument k nějakému subsystému | Podívejte se do sekce 3 (Katalog dokumentace) nebo sekce 4 (Navigační mapa). |
| Zjistit, co jehotovo a co zbývá udělat | Projděte sekce 5 (Etapy a úkoly) a 6 (Agregovaný todo seznam). |
| Pracovat v konkrétní roli (architekt, vývojář, analytik...) | Vyberte si perspektivu v sekci 4 a suivants navázané dokumenty. |
| Aktualizovat dokumentaci po přidání nového dokumentu | Postupujte podle pravidel v sekci 9 (Údržba orchestrátoru). |

Všechny odkazy na dokumenty jsou relativní vůči složce `docs/`.

---

# 3. Katalog dokumentace (Documentation Catalog)

Celkový počet dokumentů: **37** (všechna verze 1.0, stav Draft).

| # | Dokument | Účel (Purpose) | Verze | Stav | Primární perspektiva |
|---|----------|----------------|-------|------|----------------------|
| 00 | `00_Vision.md` | Mise, problém, definice produktu, cíle a ne-cíle VAS. | 1.0 | Draft | Architecture / Documentation |
| 01 | `01_Core_Principles.md` | Neměnné architektonické principy a axioma platformy. | 1.0 | Draft | Architecture / Governance |
| 02 | `02_Glossary.md` | Oficiální terminologie použitá napříč platformou. | 1.0 | Draft | Documentation |
| 03 | `03_System_Architecture.md` | High-level architektura, subsystémy, hranice, toky dat. | 1.0 | Draft | Architecture |
| 04 | `04_Internal_Representation.md` | Interní reprezentace (IR) jako primární source of truth. | 1.0 | Draft | Architecture / Development |
| 04A | `04A_Versioning_Model.md` | Verzování architektury nezávislé na UI, workspace a editořích. | 1.0 | Draft | Operations |
| 05 | `05_Project_Model.md` | Project jako kořenová entita IR (vlastnictví, rozsah, konfigurace). | 1.0 | Draft | Architecture / Development |
| 06 | `06_Module_System.md` | Moduly jako architektonické hranice (nikoli složky/soubory). | 1.0 | Draft | Architecture / Development |
| 07 | `07_Artifact_System.md` | Artifacty jako primární architekturální entity. | 1.0 | Draft | Development |
| 07A | `07A_Symbol_System.md` | Univerzální adresace a reference (Symboly). | 1.0 | Draft | Development |
| 08 | `08_Dependency_System.md` | Vztahy mezi entitami na úrovni architektury. | 1.0 | Draft | Development / Analysis |
| 09 | `09_Type_System.md` | Datové modely, kontrakty, typová validace a kompatibilita. | 1.0 | Draft | Development / Analysis |
| 10 | `10_Node_System.md` | Spustitelné a strukturální jednotky uvnitř Artifactů. | 1.0 | Draft | Development |
| 11 | `11_Slot_System.md` | Extension points pro kompoziční vkládání entit. | 1.0 | Draft | Development / Extensibility |
| 12 | `12_TemplateSet_System.md` | Architektonické foundation projektů (standardy, moduly, governance). | 1.0 | Draft | Architecture / Operations |
| 13 | `13_Template_System.md` | Opakovatelná konstrukční logika generující IR struktury. | 1.0 | Draft | Development / Operations |
| 14 | `14_Governance_System.md` | Integrita, compliance, validace, vymáhání, opravy, audit. | 1.0 | Draft | Governance |
| 15 | `15_Plugin_System.md` | Primární mechanismus rozšiřitelnosti (plugin-first). | 1.0 | Draft | Operations / Extensibility |
| 15A | `15A_Workspace_System.md` | Pracovní prostředí uživatele (sezení, projekty, stav UI). | 1.0 | Draft | Architecture |
| 16 | `16_Storage_System.md` | Perzistence, obnova a přenositelnost dat platformy. | 1.0 | Draft | Operations |
| 17 | `17_Compiler_System.md` | Transformace IR do implementačních artefaktů a zdrojového kódu. | 1.0 | Draft | Compilation |
| 17A | `17A_VPF_Architecture.md` | Nativní projektový formát (VPF) jako perzistentní source of truth. | 1.0 | Draft | Operations / Storage |
| 18 | `18_Runtime_IR_System.md` | Aktivní in-memory architekturální model projektu. | 1.0 | Draft | Development / Operations |
| 18A | `18A_Provenance_System.md` | Původ, historie transformací a trasovatelnost entit. | 1.0 | Draft | Analysis / Governance |
| 19 | `19_Import_System.md` | Rekonstrukce architektury z externích zdrojů do formátu VPF. | 1.0 | Draft | Import |
| 20 | `20_Command_System.md` | Všechny modifikace architektury prováděny skrze příkazy. | 1.0 | Draft | Development / Operations |
| 21 | `21_Event_System.md` | Broadcast stavových změn a synchronizace subsystémů. | 1.0 | Draft | Operations |
| 22 | `22_Workspace_Experience_Architecture.md` | UX model: perspektivy, kontexty, pohledy, toolsety, inspektory. | 1.0 | Draft | Documentation / Architecture |
| 23 | `23_Perspective_System.md` | Interpretace kontextu bez modifikace dat. | 1.0 | Draft | Architecture |
| 24 | `24_Context_System.md` | Primární model interakce uživatele (nikoli soubory/složky). | 1.0 | Draft | Architecture |
| 25 | `25_View_System.md` | Projekce architektury pro konkrétní účely. | 1.0 | Draft | Development / Analysis |
| 26 | `26_Toolset_System.md` | Schopnosti dostupné v konkrétním kontextu. | 1.0 | Draft | Development |
| 27 | `27_Search_System.md` | Objevování, navigace a analýza architektury (nikoli souborů). | 1.0 | Draft | Analysis / Documentation |
| 28 | `28_Command_Core_Layer.md` | Textová/konzolová vrstva nad IR pro dotazování a modifikaci architektury přes SQL-like příkazy. | 1.0 | Draft | Development / Operations / Analysis |
| 29 | `29_Subsystem_Integration.md` | Integrační smlouvy, toky dat a rozhraní mezi všemi subsystémy platformy VAS. | 1.0 | Draft | Architecture / Development / Operations |
| 30 | `30_Plugin_Contract.md` | Přesné rozhraní (API), životní cyklus a bezpečnostní pravidla pro všechny pluginy VAS. | 1.0 | Draft | Development / Operations / Extensibility |
| 31 | `31_Error_Handling_Recovery.md` | Detekce, zpracování a obnova po chybách ve všech subsystémech VAS. | 1.0 | Draft | Operations / Architecture |

---

# 4. Navigační mapa podle perspektiv (Navigation Map by Perspective)

Podle `22_Workspace_Experience_Architecture.md` rozlišuje VAS následující standardní perspektivy. Každá perspektiva definuje, na které dokumenty a subsystémy se uživatel primárně zaměřuje.

## Architecture Perspective
**Zaměření:** Struktura systému, moduly, artifacty, závislosti, hranice, pravidla.
**Dokumenty:** `00_Vision.md`, `01_Core_Principles.md`, `03_System_Architecture.md`, `04_Internal_Representation.md`, `05_Project_Model.md`, `06_Module_System.md`, `07_Artifact_System.md`, `08_Dependency_System.md`, `12_TemplateSet_System.md`, `14_Governance_System.md`, `29_Subsystem_Integration.md`, `31_Error_Handling_Recovery.md`

## Development Perspective
**Zaměření:** Implementace, artifacty, nody, typy, workflow, zdrojový kód.
**Dokumenty:** `04_Internal_Representation.md`, `07_Artifact_System.md`, `07A_Symbol_System.md`, `09_Type_System.md`, `10_Node_System.md`, `11_Slot_System.md`, `13_Template_System.md`, `17_Compiler_System.md`, `18_Runtime_IR_System.md`, `20_Command_System.md`, `25_View_System.md`, `26_Toolset_System.md`, `28_Command_Core_Layer.md`, `29_Subsystem_Integration.md`, `30_Plugin_Contract.md`

## Analysis Perspective
**Zaměření:** Porozumění, dopad, složitost, závislosti, zdraví architektury.
**Dokumenty:** `08_Dependency_System.md`, `09_Type_System.md`, `18A_Provenance_System.md`, `21_Event_System.md`, `25_View_System.md`, `27_Search_System.md`, `28_Command_Core_Layer.md`

## Governance Perspective
**Zaměření:** Pravidla, porušení, politiky, audity, validace.
**Dokumenty:** `01_Core_Principles.md`, `14_Governance_System.md`, `18A_Provenance_System.md`, `20_Command_System.md`

## Operations Perspective
**Zaměření:** Úložiště, verzování, kompilace, import, pluginy, workspace.
**Dokumenty:** `04A_Versioning_Model.md`, `15_Plugin_System.md`, `15A_Workspace_System.md`, `16_Storage_System.md`, `17A_VPF_Architecture.md`, `19_Import_System.md`, `21_Event_System.md`, `28_Command_Core_Layer.md`, `29_Subsystem_Integration.md`, `30_Plugin_Contract.md`, `31_Error_Handling_Recovery.md`

## Documentation Perspective
**Zaměření:** Terminologie, vize, navigace, search, health reporty.
**Dokumenty:** `00_Vision.md`, `02_Glossary.md`, `000_Orchestrator.md`, `27_Search_System.md`

## Import Perspective
**Zaměření:** Rekonstrukce architektury z externího kódu.
**Dokumenty:** `19_Import_System.md`, `08_Dependency_System.md`, `09_Type_System.md`, `17A_VPF_Architecture.md`

## Compilation Perspective
**Zaměření:** Transformace IR do spustitelného kódu.
**Dokumenty:** `17_Compiler_System.md`, `09_Type_System.md`, `13_Template_System.md`, `18_Runtime_IR_System.md`

---

# 5. Etapy a úkoly (Stages and Tasks)

Roadmapa je rozdělena do deseti etag. Každá etapa má definovaný cíl, související dokumenty a odškrtávací seznam úkolů (todo). Úkoly je třeba po splnění zaškrtávat (`[x]`).

## Etapa 1: Základy a vize (Foundation & Vision)
**Cíl:** Schválit vizi, core principles a společnou terminologiiplatformy.
**Dokumenty:** `00_Vision.md`, `01_Core_Principles.md`, `02_Glossary.md`

- [x] Schválit vizi a misi platformy VAS (`00_Vision.md`)
- [x] Uzamknout core principles a architektonická axiomata (`01_Core_Principles.md`)
- [x] Dokončit glosář terminologie a vynutit jeho konzistentní používání (`02_Glossary.md`)
- [x] Revidovat soulad všech dosud existujících dokumentů s core principles

**Definice hotova (DoD):** Vize, principy a terminologie jsou schváleny; žádný dokument nebo návrh nesporuje core principles.

---

## Etapa 2: Jádro architektury a interní reprezentace (Core Architecture & IR)
**Cíl:** Definovat high-level architekturu a IR jako jediný source of truth.
**Dokumenty:** `03_System_Architecture.md`, `04_Internal_Representation.md`, `04A_Versioning_Model.md`

- [x] Definovat high-level architekturu, subsystémy a hranice (`03_System_Architecture.md`)
- [x] Navrhnout Internal Representation jako primární source of truth (`04_Internal_Representation.md`)
- [x] Definovat versioning model nezávislý na UI, workspace a editořích (`04A_Versioning_Model.md`)
- [x] Prokázat toky dat mezi subsystémy v architektonickém diagramu

**Definice hotova (DoD):** Architektura je dokumentována; IR je definována jako jediný source of truth; verzování pokrývá všechny vrstvy platformy.

---

## Etapa 3: Projektový a modulový model (Project & Module Model)
**Cíl:** Implementovat kořenové entity IR — Project a Module.
**Dokumenty:** `05_Project_Model.md`, `06_Module_System.md`

- [x] Implementovat Project jako kořenovou entitu IR (`05_Project_Model.md`)
- [x] Definovat Moduly jako architektonické hranice (nikoli složky ani soubory) (`06_Module_System.md`)
- [x] Propojit projekty a moduly s verzováním a governancí

**Definice hotova (DoD):** Project a Module jsou implementovatelné v kódu; moduly reprezentují architekturu, ne souborovou strukturu.

---

## Etapa 4: Základní entity (Core Entities)
**Cíl:** Implementovat Artifacty, Symboly, závislosti a typy.
**Dokumenty:** `07_Artifact_System.md`, `07A_Symbol_System.md`, `08_Dependency_System.md`, `09_Type_System.md`

- [x] Implementovat Artifacty jako primární architekturální entity (`07_Artifact_System.md`)
- [x] Implementovat Symboly jako univerzální adresační mechanismus (`07A_Symbol_System.md`)
- [x] Implementovat Dependency System jako architekturální vztahy (`08_Dependency_System.md`)
- [x] Implementovat Type System pro datové modely a kontrakty (`09_Type_System.md`)
- [x] Ověřit detekci cyklů a neplatných odkazů v dependencích

**Definice hotova (DoD):** Artifact, Symbol, Dependency a Type jsou fungující modely IR.

---

## Etapa 5: Kompozice a generování (Composition & Generation)
**Cíl:** Implementovat Nodes, Slots, TemplateSets a Templates.
**Dokumenty:** `10_Node_System.md`, `11_Slot_System.md`, `12_TemplateSet_System.md`, `13_Template_System.md`

- [x] Implementovat Node System (spustitelné a strukturální jednotky) (`10_Node_System.md`)
- [x] Implementovat Slot System jako extension points (`11_Slot_System.md`)
- [x] Definovat TemplateSety (architekturální standardy, výchozí moduly, governance, build targety) (`12_TemplateSet_System.md`)
- [x] Implementovat Template System pro generování IR skrze řízené transakce (`13_Template_System.md`)
- [x] Ověřit, že šablony generují IR entity, nikoli přímo zdrojový kód

**Definice hotova (DoD):** Nodes jsou implementovány; Slots, TemplateSets a Templates jsou implementovány ve vrstvě IR (VAS.IR) s builtou funkcionalitou; šablony vytváří IR entity přes transakce.

---

## Etapa 6: Úložiště, kompilace a runtime IR (Storage, Compilation & Runtime IR)
**Cíl:** Zajistit perzistenci (VPF), runtime model a kompilaci do kódu.
**Dokumenty:** `15A_Workspace_System.md`, `16_Storage_System.md`, `17_Compiler_System.md`, `17A_VPF_Architecture.md`, `18_Runtime_IR_System.md`

- [x] Definovat VPF jako kanonický perzistentní formát na disku (`17A_VPF_Architecture.md`)
- [x] Implementovat Storage System (perzistence, obnova, portabilita) (`16_Storage_System.md`)
- [x] Implementovat Runtime IR jako aktivní in-memory model (`18_Runtime_IR_System.md`)
- [x] Implementovat Compiler System (transformace IR do zdrojového kódu a struktur projektů) (`17_Compiler_System.md`)
- [x] Implementovat Workspace System (pracovní sezení, projekty, stav UI) (`15A_Workspace_System.md`)
- [x] Ověřit bidirektionalitu IR ↔ VPF (testován: entit se uloží/načte, Module references obnoveny přes SaveProjectAsync/LoadProjectAsync)

**Definice hotova (DoD):** VPF je zapsán na disk; Storage umí obnovit projekt včetně všech vnořených entit (moduly, artifacty, symboly, spojení, pravidla) s obnovenými referencemi; Compiler generuje kód z IR; Bidirektulita IR ↔ VPF ověřena přes SaveProjectAsync/LoadProjectAsync.

---

## Etapa 7: Životní cyklus a výměna (Lifecycle & Exchange)
**Cíl:** Zajistit že všechny změny procházejí příkazy, import funguje a vše je trasovatelné.
**Dokumenty:** `18A_Provenance_System.md`, `19_Import_System.md`, `20_Command_System.md`, `21_Event_System.md` (navazuje na `04A_Versioning_Model.md`)

- [x] Implementovat Command System jako jedinou povolenou cestu modifikace architektury (`20_Command_System.md`)
- [x] Implementovat Event System pro odpojené oznámení změn (`21_Event_System.md`)
- [x] Implementovat Import System pro rekonstrukci architektury z externího kódu (`19_Import_System.md`)
- [x] Implementovat Provenance System pro trasovatelnost původu a transformací (`18A_Provenance_System.md`) — code: EntityBase.Provenance, CommandBus metadata tracking; serialized via VpfStorage
- [x] Propojit verzování se všemi provedenými změnami (traceability) — foundations in `04A_Versioning_Model.md`, integration with CommandBus provenance metadata

**Definice hotova (DoD):** Žádná úprava architektury neobchází Command System; import vytváří architekturální artefakty, ne surový kód.

---

## Etapa 8: Governance a rozšiřitelnost (Governance & Extensibility)
**Cíl:** Zajistit architekturální integritu a plugin-first extensibilitu.
**Dokumenty:** `14_Governance_System.md`, `15_Plugin_System.md`

- [x] Implementovat Governance System (politiky, pravidla, kontroly, vymáhání, opravy, audit) (`14_Governance_System.md`) — kód: VAS.Governance (IPolicy, IRule, ICheck, IValidator, GovernanceSystem, Enforcement, AuditRecord, GovernanceProfile)
- [x] Implementovat Plugin System jako primární mechanismus rozšiřitelnosti (`15_Plugin_System.md`) — kód: VAS.Plugins (IPlugin, IPluginHost, PluginHost, IPluginContract, PluginMetadata, PluginSandbox)
- [x] Definovat governance profily (Development, Production, Enterprise, Security Hardened, Regulated Industry) — kód: GovernanceProfile s předdefinovanými profily
- [x] Zajistit, že žádný plugin nemůže obejít governanci — kód: PluginHost validuje kontrakt, PluginSandbox izoluje, CommandBus vynucuje Governance před exekucí
- [x] Definovat Plugin Contract (rozhraní, lifecycle, schopnosti, oprávnění) (`30_Plugin_Contract.md`) — kód: IPluginContract, PluginMetadata, Capability, Permission
- [x] Implementovat sandbox pro izolaci pluginů (`30_Plugin_Contract.md`) — kód: PluginSandbox s try/catch izolací a PluginSecurityException
- [x] Definovat bezpečnostní model a matrici oprávnění pro pluginy (`30_Plugin_Contract.md`) — kód: Permission enum, vynucováno v PluginHost a CommandBus

**Definice hotova (DoD):** Governance předchází generování a perzistenci; pluginy jsou registrované a validované; Plugin Contract je definován a pluginy běží v izolovaném sandboxu.

---

## Etapa 9: Uživatelský prožitek a navigace (User Experience & Navigation)
**Cíl:** Uživatel naviguje architekturou, nikoli soubory; kontext-centrické UX.
**Dokumenty:** `22_Workspace_Experience_Architecture.md`, `23_Perspective_System.md`, `24_Context_System.md`, `25_View_System.md`, `26_Toolset_System.md`, `27_Search_System.md`

- [x] Definovat Workspace Experience Architecture (perspektivy, kontexty, pohledy, toolsety, inspektory) (`22_Workspace_Experience_Architecture.md`)
- [x] Implementovat Perspective System (interpretace kontextu) (`23_Perspective_System.md`)
- [x] Implementovat Context System (primární model interakce) (`24_Context_System.md`)
- [x] Implementovat View System (projekce architektury) (`25_View_System.md`)
- [x] Implementovat Toolset System (schopnosti vázané na kontext) (`26_Toolset_System.md`)
- [x] Implementovat Search System jako hlavní navigační mechanismus (`27_Search_System.md`)
- [x] Ověřit, že uživatel naviguje architekturou, nikoli souborovou strukturou
- [x] Definovat syntaxi a model příkazů Command Core Layer (`28_Command_Core_Layer.md`)
- [x] Implementovat dotazovací režim (FIND, SHOW) nad IR/Search
- [x] Implementovat akční režim (DO) přes Command System + Governance
- [x] Integrovat Context Entry (vstup do kontextu přes příkaz `CONTEXT OPEN`)

**Definice hotova (DoD):** Všechny perspektivy jsou funkční; search indexuje architekturu; UX je kontext-centrický; Command Core Layer umožňuje vstup do kontextu architektury přes textové příkazy; workspac spravuje perspektivy, kontexty, pohledy a toolsety v runtime; integrace CONTEXT OPEN umožňuje vstup do kontextu architektury bez nutnosti procházet souborovou strukturu.

---

## Etapa 10: Integrace, ověření a vydání (Integration & Release)
**Cíl:** Konsistence celé dokumentace, finální ověření a schválení orchestrátoru.
**Dokumenty:** všechny (`docs/`)

- [ ] Provést cross-document revizi: soulad všech dokumentů s core principles
- [ ] Ověřit bidirektionalitu vizuální podoba ↔ zdrojový kód (axioma A6)
- [ ] Ověřit, že generovaný kód prochází governancí před persistencí (A4, G4, G5)
- [ ] Sestavit finální health report dokumentace (viz metriky v sekci 8)
- [ ] Změnit Status tohoto dokumentu z Draft na Release Candidate a následně na Approved
- [ ] Validovat integrační smlouvy v `29_Subsystem_Integration.md` proti všem subsystémům
- [ ] Ověřit, že `28_Command_Core_Layer.md` správně mapuje CCL příkazy na Command objekty
- [ ] Ověřit, že všechny cross-links v orchestrátoru jsou konzistentní
- [ ] Definovat Error Handling & Recovery systém (kategorie chyb, detekce, obnova) (`31_Error_Handling_Recovery.md`)
- [ ] Implementovat transakční atomicitu a rollback pro všechny Commandy (`31_Error_Handling_Recovery.md`)
- [ ] Definovat audit a provenance pro chybové stavy (`31_Error_Handling_Recovery.md`)

**Definice hotova (DoD):** Všechny dokumenty jsou konsistentní; všechny předchozí etapy mají splněnou DoD; orchestrátor je schválen; integrační smlouvy jsou ověřeny; chybové stavy jsou odchytávány a systém se obnovuje do konzistentního stavu.

---

# 6. Agregovaný todo seznam (Global Todo)

Níže je všechny úkoly z etag 1–10 shromážděny v jednom seznamu pro snadné sledování pokroku.

**Etapa 1 – Základy a vize**
- [x] Schválit vizi a misi platformy VAS (`00_Vision.md`)
- [x] Uzamknout core principles a architektonická axiomata (`01_Core_Principles.md`)
- [x] Dokončit glosář terminologie a vynutit jeho konzistentní používání (`02_Glossary.md`)
- [x] Revidovat soulad všech dosud existujících dokumentů s core principles

**Etapa 2 – Jádro architektury a IR**
- [x] Definovat high-level architekturu, subsystémy a hranice (`03_System_Architecture.md`)
- [x] Navrhnout Internal Representation jako primární source of truth (`04_Internal_Representation.md`)
- [x] Definovat versioning model nezávislý na UI, workspace a editořích (`04A_Versioning_Model.md`)
- [x] Prokázat toky dat mezi subsystémy v architektonickém diagramu

**Etapa 3 – Projektový a modulový model**
- [x] Implementovat Project jako kořenovou entitu IR (`05_Project_Model.md`)
- [x] Definovat Moduly jako architektonické hranice (`06_Module_System.md`)
- [x] Propojit projekty a moduly s verzováním a governancí

**Etapa 4 – Základní entity**
- [x] Implementovat Artifacty jako primární architekturální entity (`07_Artifact_System.md`)
- [x] Implementovat Symboly jako univerzální adresační mechanismus (`07A_Symbol_System.md`)
- [x] Implementovat Dependency System jako architekturální vztahy (`08_Dependency_System.md`)
- [x] Implementovat Type System pro datové modely a kontrakty (`09_Type_System.md`)
- [x] Ověřit detekci cyklů a neplatných odkazů v dependencích

**Etapa 5 – Kompozice a generování**
- [x] Implementovat Node System (`10_Node_System.md`)
- [x] Implementovat Slot System jako extension points (`11_Slot_System.md`)
- [x] Definovat TemplateSety (`12_TemplateSet_System.md`)
- [x] Implementovat Template System pro generování IR skrze transakce (`13_Template_System.md`)
- [x] Ověřit, že šablony generují IR, nikoli přímo zdrojový kód

**Etapa 6 – Úložiště, kompilace a runtime IR**
- [x] Definovat VPF jako kanonický perzistentní formát (`17A_VPF_Architecture.md`)
- [x] Implementovat Storage System (`16_Storage_System.md`)
- [x] Implementovat Runtime IR (`18_Runtime_IR_System.md`)
- [x] Implementovat Compiler System (`17_Compiler_System.md`)
- [x] Implementovat Workspace System (`15A_Workspace_System.md`)
- [x] Ověřit bidirektionalitu IR ↔ VPF

**Etapa 7 – Životní cyklus a výměna**
- [x] Implementovat Command System (`20_Command_System.md`) — kód: VAS.Commands
- [x] Implementovat Event System (`21_Event_System.md`) — kód: VAS.Events
- [x] Implementovat Import System (`19_Import_System.md`) — kód: VAS.Import
- [x] Implementovat Provenance System (`18A_Provenance_System.md`) — kód: EntityBase.Provenance, CommandBus metadata tracking; serializace přes VpfStorage
- [x] Propojit verzování se všemi změnami — základy v `04A_Versioning_Model.md`, integrace přes CommandBus provenance metadata

**Etapa 8 – Governance a rozšiřitelnost**
- [x] Implementovat Governance System (`14_Governance_System.md`) — kód: VAS.Governance
- [x] Implementovat Plugin System (`15_Plugin_System.md`) — kód: VAS.Plugins
- [x] Definovat governance profily — kód: GovernanceProfile
- [x] Zajistit, že žádný plugin nemůže obejít governanci — kód: PluginHost, PluginSandbox, CommandBus

**Etapa 9 – UX a navigace**
- [x] Definovat Workspace Experience Architecture (`22_Workspace_Experience_Architecture.md`)
- [x] Implementovat Perspective System (`23_Perspective_System.md`)
- [x] Implementovat Context System (`24_Context_System.md`)
- [x] Implementovat View System (`25_View_System.md`)
- [x] Implementovat Toolset System (`26_Toolset_System.md`)
- [x] Implementovat Search System (`27_Search_System.md`)
- [x] Ověřit navigaci architekturou, nikoli soubory
- [x] Definovat syntaxi a model příkazů Command Core Layer (`28_Command_Core_Layer.md`)
- [x] Implementovat dotazovací režim (FIND, SHOW) nad IR/Search
- [x] Implementovat akční režim (DO) přes Command System + Governance
- [x] Integrovat Context Entry (vstup do kontextu přes příkaz `CONTEXT OPEN`)

**Etapa 10 – Integrace, ověření a vydání**
- [ ] Cross-document revize souladu s core principles
- [ ] Ověřit bidirektionalitu vizuální podoba ↔ zdrojový kód (axioma A6)
- [ ] Ověřit generovaný kód přes governance před persistencí (A4, G4, G5)
- [ ] Sestavit finální health report dokumentace (sekce 8)
- [ ] Schválit tento orchestrátor (Status: Approved)

- [ ] Validovat integrační smlouvy v `29_Subsystem_Integration.md` proti všem subsystémům
- [ ] Ověřit, že `28_Command_Core_Layer.md` správně mapuje CCL příkazy na Command objekty
- [ ] Ověřit, že všechny cross-links v orchestrátoru jsou konzistentní
- [ ] Definovat Plugin Contract (rozhraní, lifecycle, schopnosti, oprávnění) (`30_Plugin_Contract.md`)
- [ ] Implementovat sandbox pro izolaci pluginů (`30_Plugin_Contract.md`)
- [ ] Definovat bezpečnostní model a matrici oprávnění pro pluginy (`30_Plugin_Contract.md`)
- [ ] Definovat Error Handling & Recovery systém (kategorie chyb, detekce, obnova) (`31_Error_Handling_Recovery.md`)
- [ ] Implementovat transakční atomicitu a rollback pro všechny Commandy (`31_Error_Handling_Recovery.md`)
- [ ] Definovat audit a provenance pro chybové stavy (`31_Error_Handling_Recovery.md`)
---

# 7. Vztahy mezi dokumenty (Document Relationships)

Následující textový strom znázorňuje primární navigační a závislostní vztahy mezi dokumenty. Šipka `→` znamená „navazuje na / rozvíjí“.

```
000_Orchestrator.md  (tento dokument – hlavní navigační bod)
│
├─ 00_Vision.md
│   └─→ 01_Core_Principles.md
│       └─→ 02_Glossary.md
│
├─ 03_System_Architecture.md
│   └─→ 04_Internal_Representation.md
│       └─→ 04A_Versioning_Model.md
│
├─ 05_Project_Model.md
│   └─→ 06_Module_System.md
│
├─ 07_Artifact_System.md
│   ├─→ 07A_Symbol_System.md
│   ├─→ 08_Dependency_System.md
│   └─→ 09_Type_System.md
│
├─ 10_Node_System.md
│   ├─→ 11_Slot_System.md
│   ├─→ 12_TemplateSet_System.md
│   └─→ 13_Template_System.md
│
├─ 15A_Workspace_System.md
│   ├─→ 16_Storage_System.md
│   ├─→ 17_Compiler_System.md
│   ├─→ 17A_VPF_Architecture.md
│   └─→ 18_Runtime_IR_System.md
│
├─ 18A_Provenance_System.md
│   ├─→ 19_Import_System.md
│   ├─→ 20_Command_System.md
│   └─→ 21_Event_System.md
│
├─ 14_Governance_System.md
│   └─→ 15_Plugin_System.md
│
└─ 22_Workspace_Experience_Architecture.md
    ├─→ 23_Perspective_System.md
    ├─→ 24_Context_System.md
    ├─→ 25_View_System.md
    ├─→ 26_Toolset_System.md
    └─→ 27_Search_System.md
├─ 28_Command_Core_Layer.md
│   ├─→ 20_Command_System.md
│   ├─→ 27_Search_System.md
│   ├─→ 24_Context_System.md
│   └─→ 04_Internal_Representation.md
└─ 29_Subsystem_Integration.md
    └─→ všechny dokumenty (mezisystémové smlouvy)
├─ 30_Plugin_Contract.md
│   ├─→ 20_Command_System.md
│   ├─→ 14_Governance_System.md
│   ├─→ 25_View_System.md
│   ├─→ 27_Search_System.md
│   └─→ 15_Plugin_System.md
└─ 31_Error_Handling_Recovery.md
    ├─→ 20_Command_System.md
    ├─→ 14_Governance_System.md
    ├─→ 04_Internal_Representation.md
    ├─→ 18A_Provenance_System.md
    └─→ 04A_Versioning_Model.md
```
```

Křížové propojení (cross-links):
- `14_Governance_System.md` ↔ všechny dokumenty (žádný subsystém nemusí obejít governanci)
- `27_Search_System.md` → indexuje všechny výše uvedené entity (artifacty, moduly, typy, pravidla, události, provenanci)
- `20_Command_System.md` → jediný vstup pro modifikace popsaných v ostatních dokumentech
- `28_Command_Core_Layer.md` ↔ IR, Command System, Search System, Context System (textová brána do architektury a vstup do kontextu přes SQL-like příkazy)
- `29_Subsystem_Integration.md` ↔ všechny dokumenty (definuje mezisystémové toky, hranice zodpovědnosti a integrační smlouvy)
- `30_Plugin_Contract.md` ↔ Command System, Governance, View System, Search System, Plugin System (rozšíření platformy přes registrované schopnosti)
- `31_Error_Handling_Recovery.md` ↔ Command System, Governance, IR, Provenance, Versioning (detekce, obnova a audit chyb)

---

# 8. Stav dokumentace a metriky (Documentation Status & Metrics)

| Metrika | Hodnota |
|---|---|
| Celkový počet dokumentů | 37 |
| Dokumentů s verzí 1.0 | 37 / 37 |
| Dokumentů ve stavu Draft | 37 / 37 |
| Dokumentů ve stavu Approved | 0 / 37 |
| Pokrytí etag (1–10) | 10 / 10 |
| Celkový počet úkolů (todo) | 67 |
| Splněno úkolů | 51 / 67 |

**Poznámka:** Metriky se aktualizují ručně v této sekci při každé významné změně dokumentace nebo schválení dokumentu. Health skóre dokumentace nikdy nenahrazuje samotnou validaci obsahu (podle `14_Governance_System.md`).

---

# 9. Údržba orchestrátoru (Maintaining this Document)

Tento dokument je zodpovědný za konzistenci celé dokumentace. Pravidla údržby:

1. **Při přidání nového dokumentu do `docs/`:** přidat řádek do tabulky v sekci 3, přiřadit dokumentu perspektivu v sekci 4 a případně přiřadit úkoly do odpovídající etapy v sekci 5.
2. **Při změně verze nebo stavu dokumentu:** aktualizovat sloupec Verze/Stav v sekci 3 a metriky v sekci 8.
3. **Při splnění úkolu:** změnit `[ ]` na `[x]` v sekci 5 a 6.
4. **Při změně core principles:** provést cross-document revizi (etapa 10) a aktualizovat navigační mapy.
5. **Tento dokument nikdy nemá nahrazovat obsah dílčích dokumentů:** slouží pouze jako navigace a sledovač pokroku.

---

# Core Principle

Orchestrátor je jediný autoritativní navigační bod a sledovač pokroku pro celou dokumentaci VAS. Všechny dokumenty v `docs/` jsou rovnocenné; tento dokument pouze usnadňuje jejich objevování, navazování a postupnou implementaci dle definovaných etag.