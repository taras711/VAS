# VAS - Error Handling & Recovery

Version: 1.0
Status: Draft

---

# 1. Účel (Purpose)

Tento dokument definuje **Error Handling & Recovery systém** platformy VAS — pravidla pro detekci, hlášení, zpracování a obnovu po chybách ve všech subsystémech.

Cílem je zajistit, že:

- Žádná chyba nesmí poškodit Interní Reprezentaci (IR) nebo VPF.
- Každá chyba je detekována, zaznamenána a nahlášena uživateli.
- Systém se dokáže vrátit do posledního konzistentního stavu.
- Všechny chyby jsou trasovatelné přes Provenance a Audit.

---

# 2. Filozofie (Philosophy)

- **Fail-safe** — selhání jakékoliv operace nesmí vést k poškození dat.
- **Atomicita** — buď celá transakce proběhne úspěšně, nebo žádná část se neprojeví v IR.
- **Transparence** — uživatel vždy vidí, co selhalo, proč a co se s tím děje.
- **Obnovitelnost** — po chybě se systém vrátí do známého konzistentního stavu.
- **Trasovatelnost** — každá chyba je zaznamenána s kontextem (kdo, kdy, co, proč).

---

# 3. Kategorie chyb (Error Categories)

| Kategorie | Popis | Příklady | Závažnost |
|-----------|-------|----------|-----------|
| **Validation Error** | Governance zamítla Command | Duplicitní název, cyklus v dependencích, neplatný typ | Warning / Error |
| **Storage Error** | Selhání zápisu/čtení z VPF | Disk plný, poškozený soubor, přístup odepřen | Critical |
| **Sync Error** | Selhání synchronizace Runtime IR ↔ VPF | Nekonzistentní stav, chybějící entita | Critical |
| **Plugin Error** | Selhání pluginu | Výjimka, timeout, neplatná schopnost | Error |
| **Command Error** | Chyba při exekuci Commandu | Neplatné parametry, chybějící dependency | Error |
| **Search Error** | Chyba v Search indexu | Neplatný odkaz, nekonzistentní index | Warning |
| **Import Error** | Chyba při rekonstrukci architektury | Nepodporovaný formát, poškozený soubor | Error |
| **Compile Error** | Chyba při kompilaci IR do kódu | Neznámý typ, chybějící šablona | Error |
| **Context Error** | Chyba v kontextu uživatele | Neexistující kontext, neplatný výběr | Warning |

---

# 4. Tabulka chybových stavů a obnovy

| Chybový stav | Detekce | Akce systému | Obnovení (Recovery) |
|--------------|---------|--------------|---------------------|
| Governance zamítne Command | Governance vrátí `Rejected` | Command System nevytvoří Transaction | Uživateli vrácen chybový výsledek, IR beze změny |
| Selhání zápisu do VPF | Storage System vyhodí výjimku | Transakce označena jako `Failed` | Runtime IR není aktualizován, Event není emitován, uživatel upozorněn |
| Selhání synchronizace Runtime IR | Runtime IR detekuje nekonzistenci s VPF | IR je vrácen do posledního platného stavu z VPF | Provenance zaznamená pokus o obnovu, uživatel upozorněn |
| Chyba v Search indexu | Search detekuje neplatný odkaz nebo nekonzistenci | Index označen jako nekonzistentní | Inkrementální reindexace z IR |
| Chyba pluginu | Platforma zachytí výjimku nebo timeout | Plugin izolován, Command zamítnut | Systém pokračuje bez pluginu, chyba zaznamenána do Provenance |
| Selhání Commandu (exekuce) | Command System detekuje chybu během běhu | Transaction označen jako `Failed` | Rollback změn, IR vrácen do předchozího stavu |
| Chyba importu | Import System detekuje neplatný formát | Import přerušen, nessuna entita vytvořena | Uživatel informován o souboru a řádku chyby |
| Chyba kompilace | Compiler System detekuje nevalidní IR | Kompilace přerušena, výstup není vygenerován | IR beze změny, uživatel vidí chybové hlášení |
| Selhání síťového přístupu (plugin) | Plugin vyhodí síťovou výjimku | Akce zamítnuta | Uživatel upozorněn, plugin izolován |
| Nedostatek paměti (System Error) | Platforma detekuje kritický stav | Operace pozastavena | Uživatel vyzván k uvolnění prostředků, systém pokračuje v omezeném režimu |

Všechny chyby musí být auditovatelné a trasovatelné přes Provenance a Versioning.

---
| **System Error** | Chyba platformy (jádro) | Nedostatek paměti, vnitřní chyba | Critical |

---

# 5. Transakční atomicita a rollback

Každá modifikace architektury probíhá v rámci Command → Transaction toku:

```
Command vytvořen
      │
      ▼
Validace (Governance)
      │
      ├─ Zamítnuto ───▶ Žádná změna, chyba nahlášena
      │
      └─ Schváleno ───▶ Transaction vytvořena
                            │
                            ▼
                      Zápis do VPF (Storage)
                            │
                            ├─ Úspěch ───▶ Runtime IR synchronizován, Event emitován
                            │
                            └─ Selhání ───▶ Rollback: VPF vrácen do předchozího stavu
                                              Runtime IR není aktualizován
                                              Event není emitován
                                              Chyba zaznamenána do Provenance
```

---

# 7. Design constraints

Error Handling & Recovery systém musí splňovat:

- **Žádná ztracená data** — selhání operace nesmí vést ke ztrátě dat v IR nebo VPF.
- **Žádné částečné stavy** — buď celá transakce proběhne, nebo žádná část.
- **Vždy konzistentní IR** — IR musí být vždy v konzistentním stavu, i během selhání.
- **Uživatel vždy informován** — každá chyba musí být nahlášena uživateli srozumitelným způsobem.
- **Trasovatelnost** — každá chyba je zaznamenána v Provenance a je dohledatelná.
- **Rozšiřitelnost** — nové kategorie chyb mohou být přidány pluginy.
- **Deterministická obnova** — stejná chyba za stejných podmínek má stejný proces obnovení.

---

# Core Principle

Error Handling & Recovery zajišťuje, že VAS zůstává v konzistentním stavu i při selhání: každá chyba je detekována, zaznamenána, nahlášena uživateli a systém se vrátí do posledního platného stavu bez poškození IR nebo VPF.

**Pravidla atomicity:**

1. Pokud selže zápis do VPF, Transaction je označen jako `Failed` a IR není změněn.
2. Pokud selže synchronizace Runtime IR, IR je obnoven z posledního platného VPF snapshotu.
3. Žádná částečná transakce nemůže zůstat v systému.
4. Všechny stavy transakce (`Created`, `Validated`, `Pending`, `Approved`, `Executed`, `Rejected`, `Failed`, `Archived`) jsou sledovány Command Systemem.

---

# 6. Audit a Provenance při chybách

Každá chyba je zaznamenána s následujícími metadaty:

| Pole | Popis |
|------|-------|
| `ErrorId` | Jedinečný identifikátor chyby |
| `Timestamp` | Čas vzniku chyby |
| `ErrorCategory` | Kategorie z tabulky v sekci 3 |
| `Severity` | Závažnost (Warning, Error, Critical) |
| `IssuedBy` | Kdo akci inicioval (uživatel, plugin, systém) |
| `CommandId` | Související Command (pokud existuje) |
| `TransactionId` | Související Transaction (pokud existuje) |
| `AffectedEntities` | Seznam entit IR, které byly dotčeny |
| `ErrorMessage` | Lidsky čitelný popis chyby |
| `RecoveryAction` | Jaká akce obnovení byla provedena |
| `StackTrace` | Technický stack trace (pro vývojáře) |

Tyto záznamy jsou ukládány do Provenance Systemu a jsou přístupné přes Search a View Systemy (např. v Table View pro audity).