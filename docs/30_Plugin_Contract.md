# VAS - Plugin Contract

Version: 1.0
Status: Draft

---

# 1. Účel (Purpose)

Tento dokument definuje **Plugin Contract** — přesné rozhraní (API), životní cyklus a bezpečnostní pravidla pro všechny pluginy platformy VAS.

Nahrazuje a rozšiřuje obecný popis v `15_Plugin_System.md` o konkrétní implementační detaily: jaké rozhraní musí plugin implementovat, jak se registruje, jaké akce může provádět a jak je izolován od jádra platformy.

Pluginy jsou primárním mechanismem rozšiřitelnosti VAS. Tento kontrakt zaručuje, že jakýkoliv plugin splňující tato pravidla bude kompatibilní s jakoukoliv verzí platformy VAS 1.x.

---

# 2. Filozofie (Philosophy)

- **Core remains minimal** — jádro platformy je záměrně minimální. Všechny nadstandardní funkce patří do pluginů.
- **Plugin cannot bypass core** — žádný plugin nemůže obejít Command System, Governance nebo IR.
- **Explicit contract** — plugin musí deklarovat, co poskytuje, a platforma musí být schopna ověřit, zda kontrakt dodržuje.
- **Fail-safe loading** — selhání jednoho pluginu nesmí ohrozit celou platformu.

---

# 3. Plugin kontrakt (Contract Overview)

Každý plugin musí implementovat následující rozhraní:

| Komponenta | Povinný | Popis |
|------------|---------|-------|
| Plugin metadata | Ano | `PluginId`, `Name`, `Version`, `Author`, `Description`, `MinVASVersion` |
| Plugin entry point | Ano | Třída/funkce volána při načtení pluginu |
| Lifecycle hooks | Ano | `OnLoad`, `OnInitialize`, `OnShutdown`, `OnUnload` |
| Capabilities declaration | Ano | Seznam capacités: Commands, Validators, Rules, View Types, etc. |
| Permissions declaration | Ano | Seznam oprávnění, která plugin vyžaduje |
| Error handling | Ano | Vlastní zachytávání chyb, nesmí rozbít platformu |

---

# 4. Metadatový model pluginu

Každý plugin musí exposeovat statický metadata objekt:


---

# 5. Životní cyklus pluginu (Lifecycle)

```
Not Loaded
   │
   ▼
Load ─────────────▶ OnLoad()
   │                   │
   │                   ▼
   │             Initialize ────▶ OnInitialize()
   │                   │
   │                   ▼
   │             Active ───────▶ Běží, registrované schopnosti jsou dostupné
   │                   │
   │              Shutdown ───▶ OnShutdown()
   │                   │
   │                   ▼
   │             Unloaded ◀───── OnUnload()
   │
   └─ Fail ─────────▶ PluginError (izolován, platforma pokračuje)
```

### Fáze lifecycle:

1. **Load** — Plugin je načten do paměti, metadata jsou ověřena proti kontraktu.
2. **Initialize** — Plugin registruje své schopnosti (Commandy, Validators, View Types atd.) v registrech platformy.
3. **Active** — Plugin je aktivní a jeho schopnosti jsou dostupné uživateli a jiným subsystémům.
4. **Shutdown** — Plugin uvolňuje prostředky, zrušuje registrace.
5. **Unload** — Plugin je odstraněn z paměti.

Selhání v jakékoliv fázi vede do stavu `PluginError`. Plugin je izolován, platforma pokračuje bez něj, a chyba je zaznamenána do Provenance a Audit.

---

# 6. Schopnosti (Capabilities) pluginu

Plugin může registrovat následující typy schopností:

| Schopnost | Popis | Registrace přes |
|-----------|-------|-----------------|
| **Command** | Nový typ Commandu (např. `CompileToVue`) | Command System |
| **Handler** | Obsluha konkrétního Commandu | Command System |
| **Validator** | Validátor pro Governance | Governance System |
| **Rule** | Pravidlo pro Governance | Governance System |

---

# 7. Oprávnění (Permissions)

Plugin musí deklarovat všechna oprávnění, která potřebuje. Oprávnění jsou kontrolována před spuštěním jakékoliv akce.

| Oprávnění | Popis |
|-----------|-------|
| `Modify Project` | Úprava projektových entit |
| `Delete Artifact` | Smazání artifactu |
| `Install Plugin` | Instalace dalšího pluginu |
| `Execute Import` | Spuštění importu |
| `Perform Migration` | Migrace verzí |
| `Read All IR` | Čtení celého IR |
| `Write IR` | Zápis do IR (pouze přes Command) |
| `Access Storage` | Přístup k úložišti |
| `Access Network` | Přístup k síti (pro import z URL) |

Plugin bez déclarovaného oprávnění nemůže danou akci provést. Pokus o ni vede k zamítnutí Commandu Governancí.

---

# 8. Bezpečnostní izolace (Sandbox)

- Plugin běží v izolovaném kontextu (sandbox).
- Plugin nemá přímý přístup k souborovému systému kromě deklarovaných cest.
- Plugin nemá přímý přístup k síti kromě deklarovaných endpointů.
- Plugin nemůže přistupovat k interním datovým strukturám IR přímo — pouze přes rozhraní (IR API, Command System, Search).
- Selhání pluginu (výjimka, zamrznutí) je zachyceno platformou a plugin je izolován.

---

# 9. Registrace a découverte

1. Plugin je umístěn do složky `plugins/` nebo nainstalován přes CLI/UI.
2. Platforma načte metadata pluginu a ověří kontrakt (verze, schopnosti, oprávnění).
3. Pokud kontrakt není splněn, plugin je odmítnut a chyba je nahlášena uživateli.
4. Plugin je inicializován a jeho schopnosti jsou zaregistrovány v odpovídajících registrech.

---

# 11. Integrace s ostatními subsystémy

| Subsystém | Role pluginu |
|-----------|-------------|
| **Command System** | Registrace Commandů a Handlerů |
| **Governance System** | Registrace Rule, Validator, Policy |
| **View System** | Registrace View Typů a Rendererů |
| **Search System** | Registrace Search Providerů |
| **Compiler System** | Registrace Compilerů pro konkrétní cíle |
| **Import System** | Registrace Importerů pro formáty |
| **Template System** | Registrace Templateů |
| **Context System** | Přístup k aktivnímu kontextu (pouze pro čtení) |
| **Provenance System** | Zápis původu změn provedených pluginem |
| **Versioning System** | Účast na verzování změn |

---

# 12. Design constraints

Plugin musí být:

- **Rozšiřitelný** — může přidat jakoukoliv schopnost z tabulky v sekci 6.
- **Bezpečný** — nemůže obejít Governance, Command System nebo IR.
- **Izolační** — selhání pluginu nesmí ovlivnit ostatní pluginy nebo platformu.
- **Deterministický** — stejný vstup dává stejný výstup.
- **Auditatelný** — všechny akce pluginu jsou trasovatelné přes Provenance.
- **Verzovatelný** — má vlastní verzi a deklaruje minimální verzi VAS.

---

# Core Principle

Plugin Contract je smlouva mezi platformou VAS a jejími rozšířeními: plugin rozšiřuje platformu pouze přes registrované schopnosti, nikdy neobchází Command System, Governance ani IR, a běží v bezpečném izolovaném pásmu.
5. Uživatel může plugin povolit/zakázat v nastavení Workspace.

---

# 10. Příklad: Naming Rule Plugin

Následující příklad ukazuje plugin, který přidá pravidlo pro命名 konvenci komponent:

```typescript
// plugin-metadata.json
{
  "PluginId": "vas-plugin-naming-rule",
  "Name": "Naming Rule Plugin",
  "Version": "1.0.0",
  "MinVASVersion": "1.0.0",
  "Capabilities": ["Rule", "Validator"],
  "Permissions": ["Read All IR"]
}
```

```typescript
// plugin.ts
class NamingRulePlugin implements PluginContract {
  OnLoad() { /* inicializace */ }
  OnInitialize() {
    Governance.registerRule({
      RuleId: "naming-pascal-case-components",
      Name: "Components must use PascalCase",
      Category: "Naming",
      Severity: "Warning",
      Condition: "artifact.type == 'Component' && !artifact.name.match(/^[A-Z][a-zA-Z0-9]*$/)",
      Metadata: { pluginId: "vas-plugin-naming-rule" }
    });
    Governance.registerValidator({
      ValidatorId: "naming-validator",
      RuleId: "naming-pascal-case-components",
      Execute: (artifact) => validatePascalCase(artifact.name)
    });
  }
  OnShutdown() { /* vyčištění */ }
  OnUnload() { /* odstranění registrací */ }
}
```
| **View Type** | Nový typ pohledu (např. `VueComponentTree`) | View System |
| **Renderer** | Vykreslovač pro View | View System |
| **Search Provider** | Zdroj pro Search System | Search System |
| **Importer** | Import z konkrétního formátu | Import System |
| **Compiler** | Kompilace do konkrétního cíle | Compiler System |
| **Template** | Šablona pro generování IR | Template System |

Každá schopnost musí mít unique identifier a musí projít validací před registrací.
```
PluginMetadata {
  PluginId: string          // Jedinečný identifikátor (např. "vas-plugin-vue-compiler")
  Name: string              // Lidsky čitelný název
  Version: string           // Semver (např. "1.0.0")
  Author: string            // Autor nebo organizace
  Description: string       // Krátký popis účelu
  MinVASVersion: string     // Minimální podporovaná verze VAS (např. "1.0.0")
  Capabilities: Capability[] // Seznam schopností pluginu
  Permissions: Permission[] // Seznam požadovaných oprávnění
  Dependencies: string[]    // Seznam PluginId dalších pluginů, na kterých závisí
}
```