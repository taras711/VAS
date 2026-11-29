# VAS - Command Core Layer

Version: 1.0
Status: Draft

---

# 1. Účel (Purpose)

Tento dokument definuje **Command Core Layer (CCL)** — textovou/konzolovou vrstvu nad Interní Reprezentací (VAS IR), která umožňuje uživateli dotazovat se, procházet a modifikovat architekturu prostřednictvím strukturovaných příkazů (SQL-like nebo konzole).

CCL je most mezi uživatelským záměrem a IR: přes příkazy uživatel **vstupuje do konkrétního kontextu** architektury (konkrétní artifact, modul, typ, symbol, dependency…) a v rámci tohoto kontextu pracuje s jeho daty, komponentami a vztahy.

CCL není náhradou za GUI, ale jeho rozšířením pro pokročilou navigaci, skriptování, automatizaci a hlubokou analýzu.

---

# 2. Filozofie (Philosophy)

Tradiční uživatelské rozhraní postačuje pro běžnou vizuální práci. Pro power usery, architekty a integrační scénáře je však nutné textové rozhraní, které umožňuje:

- Rychlé přepínání mezi kontexty bez klikání v menu.
- Skriptování opakovaných operací nad architekturou.
- Hluboké dotazování a filtrování entit a jejich vztahů.
- Přesnou kontrolu nad tím, co a jak se modifikuje.

CCL přistupuje k architektuře stejně jako SQL k databázi — uživatel nepracuje se soubory, ale s architekturálními entitami přímo.

---

# 3. Základní principy (Core Principles)

**CC1 — IR First**
Všechny příkazy operují proti Interní Reprezentaci (IR), nikoli proti souborům nebo cestám na disku.

**CC2 — Context by Command**
Každý příkaz buď vstoupí do kontextu (např. otevře konkrétní artifact), nebo v rámci aktivního kontextu pracuje. Příkaz je vstupní branou do kontextu.

**CC3 — Deklarativní a imperativní režim**
CCL podporuje jak dotazovací příkazy (SELECT-like — „co je tady?“), tak akční příkazy (DO-like — „udělej tohle“).

**CC4 — Determinismus**
Stejný příkaz vrací za stejných podmínek vždy stejný výsledek.

**CC5 — Governance First**
Každý modifikační příkaz musí před exekucí a perzistencí projít Governance Systemem. Žádný příkaz nemůže obejít validaci.

**CC6 — Reverzibilita**
Akční příkazy jsou zabaleny do Command Systemu (transakce) a jsou reverzibilní (undo/redo).

**CC7 — Framework Independence**
CCL je nezávislá na konkrétním frontend frameworku, programovacím jazyce nebo UI technologii.

---

# 4. Architekturní zařazení (Architectural Position)

```
Uživatel
   │
   ▼
Command Core Layer (CCL)  ◀── textové příkazy / konzole
   │
   ├─ dotazy ────────────▶ Search System / IR indexy
   │
   └─ akce ───────────────▶ Command System ──▶ Governance ──▶ IR (perzistence)
```

CCL leží nad IR a pod uživatelským rozhraním. Dotazovací příkazy čtou z IR (přes Search indexy), modifikační příkazy procházejí Command Systemem a Governancí před zápisem do IR.

---

# 5. Model příkazů (Command Model)

Syntaxe příkazu je záměrně jednoduchá a připomíná SQL:

```
<AKCE> <CÍL> [PODMÍNKY] [DO KONTEXTU]
```

Kde:
- **AKCE** — `CONTEXT`, `FIND`, `SHOW`, `DO`, `VALIDATE`, `EXPORT`, `IMPORT` atd.
- **CÍL** — typ entity (artifact, module, type, symbol, dependency, node, slot, template, rule, version…).
- **PODMÍNKY** — volitelné filtry (WHERE-like).
- **DO KONTEXTU** — volitelné přepnutí aktivního kontextu Workspace na vybranou entitu.

### Příkladové příkazy

| Příkaz | Význam |
|--------|--------|
| `CONTEXT OPEN artifact UserService` | Vstoupí do kontextu artifactu `UserService`; všechny další příkazy working v rámci tohoto kontextu. |
| `FIND artifact WHERE type = "Service" AND module = "Billing"` | Najde všechny artifacty typu Service v modulu Billing. |
| `SHOW dependencies OF artifact UserService` | Zobrazí závislosti artifactu `UserService`. |
| `DO rename artifact UserService TO CustomerService` | Přejmenuje artifact (skrze Command System + Governance). |
| `VALIDATE rule "No Circular Dependencies" IN module Billing` | Spustí validaci pravidla nad modulem Billing. |
| `EXPORT context UserService TO file "report.md"` | Exportuje aktuální kontext do souboru. |

---

# 6. Vstup do kontextu (Context Entry)

Hlavní hodnota CCL spočívá v tom, že uživatel přes příkaz **vstoupí do kontextu** a v něm zůstává, dokud neodejde:

1. **Výběr entity** — příkaz `CONTEXT OPEN …` nebo `FIND …` identifikuje cílovou entitu (artifact, modul, typ, symbol…).
2. **Přepnutí kontextu** — Workspace přepne svůj aktivní kontext na vybranou entitu (integrace s `24_Context_System.md`).
3. **Práce v kontextu** — všechny následující příkazy (`SHOW`, `DO`, `VALIDATE`…) operují v rámci aktivního kontextu, aniž by uživatel musel entity znovu určovat.
4. **Viditelnost v UI** — aktivní kontext je zobrazen v uživatelském rozhraní (Views, Inspector, Toolsety), takže uživatel vidí, kde se nachází.
5. **Opustit kontext** — `CONTEXT CLOSE` nebo `CONTEXT OPEN <jiná entita>`.

Tímto mechanismem nahrazuje CCL složité navigování souborovou strukturou nebo menu — uživatel jde přímo k architekturálnímu smyslu entity.

---

# 7. Rozsah působnosti (Scope)

Přes CCL lze dotazovat a modifikovat následující entity IR:

- Projekty, moduly, artifacty
- Symboly, typy, dependency
- Nody, sloty, template sety, šablony
- Pravidla, politiky, governance profily
- Versiony, transakce, provenanční záznamy
- Udalosti, příkazy, search dotazy

---

# 8. Integrace s ostatními subsystémy

| Subsystém | Role v CCL |
|-----------|------------|
| **IR** | Primární source of truth; všechny operace čtou nebo zapisují do IR. |
| **Command System** (`20_Command_System.md`) | Modifikační příkazy (`DO …`) jsou přeloženy na Command objekty a exekvovány jako transakce. |
| **Governance System** (`14_Governance_System.md`) | Každá modifikace je před perzistencí validována. Žádný příkaz nemůže obejít governanci. |
| **Search System** (`27_Search_System.md`) | Dotazovací příkazy (`FIND`, `SHOW`) používají search indexy pro rychlé vyhledávání. |
| **Context System** (`24_Context_System.md`) | Aktivní kontext nastavený přes CCL je sdílen s UI a weiteren subsystémy. |
| **Provenance System** (`18A_Provenance_System.md`) | Každý příkaz je trasovatelný — kdo, kdy, co provedl nad jakou entitou. |
| **Versioning Model** (`04A_Versioning_Model.md`) | Změny provedené přes CCL jsou verzovány stejně jako jakékoliv jiné. |

---

# 9. Zabezpečení (Security)

- Příkazy respektují oprávnění uživatele. Uživatel nemůže spustit příkaz nad entitou, ke které nemá přístup.
- Citlivé entity (např. security rules, enterprise policies) jsou skryty před neoprávněnými dotazy.
- Exekuce modifikačních příkazů vyžaduje příslušná povolení v Governance profilu projektu.

---

# 10. Návrhová omezení (Design Constraints)

CCL musí být:

- **Rychlý** — dotazy odpovídají v reálném čase.
- **Deterministický** — stejný vstup dává stejný výstup.
- **Rozšiřitelný** — pluginy mohou přidávat nové akce a cíle entit.
- **Reverzibilní** — akční příkazy lze vrátit zpět.
- **Konzistentní s IR** — nikdy nepracuje s zastaralou nebo nekonzistentní kopií dat.
- **Framework Independent** — nezávislá na konkrétním UI nebo technologii.

---

# 11. Dlouhodobá vize (Long-Term Vision)

CCL se stane hlavním rozhraním pro skriptování a automatizaci architektury VAS. Uživatelé budou psát skripty pro správu architektury stejně jako databázoví administrátoři píší SQL skripty pro databázi. Příkazová řádka umožní batch operace, CI/CD integrace a programovatelnou správu architektury bez nutnosti používat myš.

---


---

# Rozdíl mezi CCL příkazem a Command objektem

CCL pracuje s dvěma typy „příkazů“, které je třeba jasně odlišit:

| Pojem | Definice | Příklad | Kde žije |
|-------|----------|---------|----------|
| **CCL command** | Uživatelský textový vstup zadávaný přes CCL konzoli | `DO rename artifact UserService TO CustomerService` | Command Core Layer (textová vrstva) |
| **Command** | Interní neměnitelný objekt v Command Systemu reprezentující záměr modifikace | Command objekt s `CommandId`, `CommandType`, `Parameters` | Command System (interní engine) |

**Postup zpracování CCL commandu:**

1. Uživatel zadá CCL command (např. `DO rename artifact UserService TO CustomerService`).
2. CCL parser přeloží textový vstup na interní Command objekt.
3. Command objekt je předán Command Systemu.
4. Command System validuje Command přes Governance System.
5. Po schválení vznikne Transaction a proběhne zápis do VPF a Runtime IR.
6. Eventy jsou emitovány a subsystémy (Search, View, Provenance, Versioning) reagují.

CCL commandy nejsou uloženy přímo do IR. Pouze jejich přeložené podoby — Command objekty — procházejí celým tokem modifikace definovaným v `20_Command_System.md`.

---

# Core Principle

Command Core Layer je textová brána do Interní Reprezentace: přes strukturované příkazy uživatel vstupuje do kontextu architektury a pracuje s jejími entitami přímo, bez nutnosti procházet souborovou strukturu.