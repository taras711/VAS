# VAS - Subsystem Integration

Version: 1.0
Status: Draft

---

# 1. Účel (Purpose)

Tento dokument definuje **Subsystem Integration Layer** — integrační smlouvy, toky dat a rozhraní mezi všemi subsystémy platformy VAS.

Slouží jako **architekturní smlouva** (contract) odpovídající na otázky:

- Jak spolu subsystémy komunikují?
- Kdo volá koho a v jakém pořadí?
- Jaká data procházejí mezi subsystémy?
- Kde se nacházejí hranice zodpovědnosti?
- Jak se provádí konkrétní operační sekvence (např. modifikace architektury)?

Tento dokument nikdy nenahrazuje jednotlivé dokumenty subsystémů, ale doplňuje je o mezisystémový pohled.

---

# 2. Filozofie (Philosophy)

Každý subsystém má jasně definovanou zodpovědnost a hranice. Subsystémy spolu komunikují přes pevně daná rozhraní, nikoli přes přímý přístup k interním datovým strukturám jiných subsystémů.

- **IR je jediný source of truth** — žádný subsystém nepracuje s vlastní kopií architektury.
- **Command System je jediný vstup pro modifikace** — žádný subsystém nemůže měnit IR přímo.
- **Governance předchází perzistenci** — každá změna je validována před zápisem do VPF.
- **Eventy propojují subsystémy asynchronně** — subsystémy reagují na změny bez přímých závislostí.

---

# 3. Přehled subsystémů a jejich zodpovědnosti

| Subsystém | Dokument | Primární zodpovědnost |
|-----------|----------|----------------------|
| Vision | `00_Vision.md` | Mise, problém, definice produktu |
| Core Principles | `01_Core_Principles.md` | Neměnné architektonické axioma |
| Glossary | `02_Glossary.md` | Společná terminologie |
| System Architecture | `03_System_Architecture.md` | High-level architektura a hranice |
| Internal Representation | `04_Internal_Representation.md` | Primární source of truth |
| Versioning Model | `04A_Versioning_Model.md` | Verzování architektury |
| Project Model | `05_Project_Model.md` | Kořenová entita IR |
| Module System | `06_Module_System.md` | Architektonické hranice |
| Artifact System | `07_Artifact_System.md` | Primární architekturální entity |
| Symbol System | `07A_Symbol_System.md` | Univerzální adresace |
| Dependency System | `08_Dependency_System.md` | Vztahy mezi entitami |
| Type System | `09_Type_System.md` | Datové modely a kontrakty |
| Node System | `10_Node_System.md` | Spustitelné a strukturální jednotky |
| Slot System | `11_Slot_System.md` | Extension points |
| TemplateSet System | `12_TemplateSet_System.md` | Architektonické foundation projektů |
| Template System | `13_Template_System.md` | Generování IR struktur |
| Governance System | `14_Governance_System.md` | Integrita, compliance, validace |
| Plugin System | `15_Plugin_System.md` | Rozšiřitelnost platformy |
| Workspace System | `15A_Workspace_System.md` | Pracovní prostředí uživatele |
| Storage System | `16_Storage_System.md` | Perzistence a obnova dat |
| Compiler System | `17_Compiler_System.md` | Transformace IR do kódu |
| VPF Architecture | `17A_VPF_Architecture.md` | Nativní projektový formát |
| Runtime IR System | `18_Runtime_IR_System.md` | Aktivní in-memory model |
| Provenance System | `18A_Provenance_System.md` | Původ a historie entit |
| Import System | `19_Import_System.md` | Rekonstrukce architektury |
| Command System | `20_Command_System.md` | Všechny modifikace architektury |
| Event System | `21_Event_System.md` | Stavové změny a synchronizace |
| Workspace Experience Architecture | `22_Workspace_Experience_Architecture.md` | UX model |
| Perspective System | `23_Perspective_System.md` | Interpretace kontextu |
| Context System | `24_Context_System.md` | Primární model interakce |
| View System | `25_View_System.md` | Projekce architektury |
| Toolset System | `26_Toolset_System.md` | Schopnosti v kontextu |
| Search System | `27_Search_System.md` | Objevování a navigace |
| Command Core Layer | `28_Command_Core_Layer.md` | Textová brána do IR |
| Subsystem Integration | `29_Subsystem_Integration.md` | Mezisystémové smlouvy (tento dokument) |

---

# 4. Základní datový tok architektury

Všechny operace v VAS následují jeden z těchto dvou toků:

## Tok A: Dotaz (čtení architektury)

```
Uživatel / GUI / CCL
      │
      ▼
Search System / IR Indexy
      │
      ▼
Runtime IR (pouze pro čtení)
      │
      ▼
Výsledek dotazu
```

## Tok B: Modifikace (zápis do architektury)

```
Uživatel / GUI / CCL / Plugin / Template / Importer
      │
      ▼
Command System (vytvoření Command objektu)

---

# 5. Sekvence klíčových operací

Následující sekvence popisují konkrétní kroky pro nejdůležitější operace v platformě.

## 5.1 Vytvoření nového artifactu

1. Uživatel (nebo plugin/template/importer) vydá záměr vytvořit artifact.
2. Command System vytvoří Command objekt (`Create Artifact`).
3. Governance System validuje Command (např. zda modul existuje, zda název není duplicitní).
4. Pokud je validace úspěšná, Command System vytvoří Transaction.
5. Storage System zapíše změnu do VPF.
6. Runtime IR se synchronizuje z VPF.
7. Event System emitne událost `ArtifactCreated`.
8. Search System aktualizuje indexy.
9. View System obnoví aktivní pohledy.
10. Provenance System zaznamená původ (kdo, kdy, proč).
11. Versioning System zaznamená verzi.

## 5.2 Přejmenování symbolu

1. Uživatel vydá záměr přejmenovat symbol (přes GUI, CCL nebo plugin).
2. Command System vytvoří Command objekt (`Rename Symbol`).
3. Governance System validuje (např. zda symbol existuje, zda nový název není zabraný, zda neporušuje naming pravidla).
4. Command System vytvoří Transaction.
5. Storage System zapíše do VPF.
6. Runtime IR se aktualizuje (všechny reference na symbol jsou aktualizovány přes Dependency System).
7. Event System emitne `SymbolRenamed`.
8. Search System aktualizuje indexy.
9. View System obnoví pohledy (Tree, Graph, Table).
10. Provenance System zaznamená změnu.

## 5.3 Aplikace šablony (Template)

## 5.4 Kompilace IR do zdrojového kódu

1. Compiler System přijímá IR jako vstup (pouze pro čtení).
2. Compiler vygeneruje implementační artefakty (zdrojové soubory, projekty, konfigurace).
3. Výstup kompilátoru se zapisuje do úložiště výstupů (nikoli do VPF).
4. Kompilace nemění IR, pouze čte z něj.
5. Pokud je kompilace součástí build pipeline, může být spouštěna přes Command System.

## 5.5 Import z externího zdroje

1. Import System přijímá externí zdroj (soubory, projekt, repozitář).
2. Import System rekonstruuje architekturu do IR prostřednictvím Commandů.

---

# 6. Integrační matice (kdo volá koho)

Následující tabulka ukazuje primární integrační vztahy. Řádek = volající subsystém, sloupec = volaný subsystém.

| Volající \ Volaný | IR | Command | Governance | Search | Event | Storage | Context | View | Toolset | Provenance | Versioning | Compiler | Import | Plugin | CCL |
|------------------|----|---------|------------|--------|-------|---------|---------|------|---------|------------|------------|----------|--------|--------|-----|
| **Command System** | ✓ (zápis) | — | ✓ | — | ✓ | ✓ | — | — | — | ✓ | ✓ | — | — | ✓ | — |
| **Governance** | ✓ (čtení) | ✓ | — | — | — | — | — | — | — | — | — | — | — | — | — |
| **Search System** | ✓ (čtení) | — | — | — | ✓ (reaktivní) | — | — | — | — | — | — | — | — | ✓ | ✓ |
| **Event System** | — | ✓ (emitace) | — | ✓ | — | — | — | ✓ | — | ✓ | — | — | — | — | — |
| **Storage System** | ✓ (perzistence) | — | — | — | — | — | — | — | — | — | — | — | — | — | — |
| **Context System** | ✓ (čtení) | — | — | — | — | — | — | ✓ | ✓ | — | — | — | — | — | ✓ |
| **View System** | ✓ (čtení IR) | ✓ (pouze skrze Command) | — | — | ✓ | — | ✓ | — | ✓ | — | — | — | — | ✓ | — |
| **Toolset System** | — | ✓ | — | — | — | — | ✓ | ✓ | — | — | — | — | — | — | — |
| **Provenance** | ✓ (čtení) | ✓ | — | — | — | — | — | — | — | — | — | — | — | — | — |
| **Versioning** | ✓ (čtení/zápis) | ✓ | — | — | — | — | — | — | — | ✓ | — | — | — | — | — |
| **Compiler** | ✓ (čtení IR) | — | ✓ | — | — | — | — | — | — | — | — | — | — | — | — |

---

# 7. Hranice zodpovědnosti (kdo smí co)

| Akce | Command System | Governance | Search | View | Plugin | CCL | Template | Importer | Compiler |
|------|---------------|------------|--------|------|--------|-----|----------|----------|----------|
| Číst IR | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Zapisovat do IR přímo | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Vytvořit Command | ✓ | ❌ | ❌ | ❌ | ✓ | ✓ | ✓ | ✓ | ❌ |
| Validovat Command | ❌ | ✓ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Vytvořit Transaction | ✓ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Zapisovat do VPF | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Synchronizovat Runtime IR | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Emitovat Event | ✓ | ❌ | ❌ | ❌ | ✓ | ❌ | ❌ | ✓ | ❌ |
| Aktualizovat Search index | ❌ | ❌ | ✓ | ❌ | ✓ | ❌ | ❌ | ❌ | ❌ |
| Renderovat View | ❌ | ❌ | ❌ | ✓ | ✓ | ❌ | ❌ | ❌ | ❌ |

---

# 8. Rozhraní mezi subsystémy (Contract Summary)

Následující seznam shrnuje klíčová rozhraní, která musí být dodržena:

- **Command → Governance:** Command objekt je předán Governance k validaci. Výsledek je `Approved` nebo `Rejected` s důvodem.
- **Governance → Command System:** Po schválení Command System vytvoří Transaction.
- **Command System → Storage:** Transaction je předán Storage k zápisu do VPF.
- **Storage → Runtime IR:** Po zápisu do VPF je Runtime IR synchronizován.
- **Runtime IR → Event System:** Každá změna IR vyvolá Event.
- **Event → Search/View/Provenance/Versioning:** Tyto subsystémy se přihlásí k relevantním Eventům a reagují.
- **View → Command:** View nikdy nemodifikuje architekturu přímo, pouze vytváří Commandy skrze Command System.
- **CCL → Command System:** CCL překládá uživatelské příkazy na Command objekty.
- **Plugin → Command System:** Pluginy registrují Commandy, Handlers, Validators a Policies, ale všechny modifikace jdou přes Command System.

---

# 9. Chybové stavy a obnovení (Recovery)

| Chybový stav | Detekce | Akce | Obnovení |
|--------------|---------|------|----------|
| Governance zamítne Command | Governance vrátí `Rejected` | Command System nevytvoří Transaction | Uživateli vrácen chybový výsledek, IR beze změny |
| Selhání zápisu do VPF | Storage System selže | Transakce je označena jako `Failed` | Runtime IR není aktualizován, Event není emitován |
| Selhání synchronizace Runtime IR | Runtime IR detekuje nekonzistenci | IR je vrácen do posledního platného stavu z VPF | Provenance zaznamená pokus o obnovu |
| Chyba v Search indexu | Search detekuje neplatný odkaz | Index je označen jako nekonzistentní | Inkrementální reindexace z IR |
| Chyba pluginu | Plugin vyhodí výjimku | Plugin je izolován, Command je zamítnut | Systém pokračuje bez daného pluginu |

Všechny selhání musí být auditovatelné a trasovatelné přes Provenance a Versioning.

---

# Core Principle

Subsystem Integration definuje pravidla, podle kterých spolu subsystémy VAS komunikují. IR je jednotný source of truth, Command System je jediný vstup pro modifikace, Governance je povinná před každou perzistencí a Eventy propojují subsystémy bez přímých závislostí.

---

# 10. Návrhová omezení (Design Constraints)

Subsystem Integration musí splňovat:

- **Žádný přímý přístup k IR:** Žádný subsystém kromě Command Systemu a Storage Systemu nemůže přímo měnit IR.
- **Žádné přeskakování Governance:** Žádná modifikace nemůže projít bez validace Governance.
- **Asynchronní vazby přes Eventy:** Subsystémy, které musí reagovat na změny, to dělají přes Eventy, nikoli přes přímá volání.
- **Deterministické toky:** Stejný vstup v Toku B musí vždy vést ke stejnému výsledku.
- **Rozšiřitelnost:** Nový subsystém se integruje přes existující rozhraní, nikoli úpravou kódu jiných subsystémů.
| Generovat zdrojový kód | ❌ | ✓ (validace) | ❌ | ❌ | ✓ | ❌ | ❌ | ❌ | ✓ |
| Rekonstruovat architekturu | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ✓ | ❌ |

**Legenda:** ✓ = smí; ❌ = nesmí (musí jít přes jiný subsystém).
| **Import** | ✓ (zápis IR) | ✓ | ✓ | — | ✓ | ✓ | — | — | — | ✓ | — | — | — | — | — |
| **Plugin** | ✓ (čtení/zápis skrze Command) | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | — | — |
| **CCL** | ✓ (čtení/zápis skrze Command) | ✓ | ✓ | ✓ | — | — | ✓ | — | — | ✓ | ✓ | — | — | — | — |

**Legenda:** ✓ = existuje primární integrační vztah; prázdno = žádný přímý vztah.
3. Každá importovaná entita je vytvořena přes Command System + Governance.
4. Po dokončení importu je emitnuta událost `ImportCompleted`.
5. Search, View, Provenance a Versioning reagují na události.

**Poznámka:** Import není reverzní kompilace. Je to rekonstrukce architektury.

1. Template System přijímá žádost o aplikaci TemplateSetu nebo konkrétní šablony.
2. Template System konstruuje IR entity přes řízené transakce (nikoli přímo).
3. Každá konstrukční akce je zabalena do Command objektu.
4. Commandy procházejí Governancí před perzistencí.
5. Po úspěšné aplikaci je emitnuta událost `TemplateApplied`.
6. Search, View, Provenance a Versioning reagují na události.

**Poznámka:** Šablony **negenerují** přímo zdrojový kód. Generují IR entity. Zdrojový kód vzniká až v Compiler Systemu.
      │
      ▼
Governance System (validace Commandu)
      │
      ├─ Zamítnuto ───▶ Chybový výsledek uživateli
      │
      └─ Schváleno ───▶ Command System (vytvoření Transaction)
                            │
                            ▼
                          Storage System (zápis do VPF)
                            │
                            ▼
                          Runtime IR (synchronizace)
                            │
                            ▼
                          Event System (emitace událostí)
                            │
                            ├─▶ Search System (aktualizace indexů)
                            ├─▶ View System (obnovení pohledů)
                            ├─▶ Provenance System (záznam původu)
                            └─▶ Versioning System (záznam verze)
```

Žádný krok v Toku B nelze přeskočit. Pokud Governance zamítne Command, Transaction nevznikne a IR zůstává beze změny.