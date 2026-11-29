using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Slot je extension point - kontrolovaný bod vkládání jiných entit.
/// Slots definují místa, kde může být něco připojeno, ale neobsahují obsah samy.
/// </summary>
public sealed class Slot : EntityBase
{
    /// <summary>
    /// Identifikátor slotu (stabilní, název se může měnit).
    /// </summary>
    public string SlotId { get; set; }

    /// <summary>
    /// Název slotu (může se měnit).
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Kategorie slotu (určuje jeho účel a kompatibilitu).
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// Omezení, která slotu přiřazujeme (typy uzlů, počet dětí atd.).
    /// </summary>
    public string Constraints { get; set; } = string.Empty;

    /// <summary>
    /// Acceptované typy entit, které do slotu mohou být připojeny.
    /// </summary>
    public List<string> AcceptedTypes { get; } = new();

    /// <summary>
    /// Metadata slotu (libovolná další data).
    /// </summary>
    public Dictionary<string, object> Metadata { get; } = new();

    /// <summary>
    /// Výchozí stav slotu.
    /// </summary>
    public SlotState State { get; set; } = SlotState.Created;

    /// <summary>
    /// Typy vazeb, které slot podporuje.
    /// </summary>
    public List<SlotBindingType> SupportedBindingTypes { get; } = new();

    /// <summary>
    /// Vytvoří nový slot se základními identifikátory.
    /// </summary>
    /// <param name="id">EntityId slotu</param>
    /// <param name="name">Název slotu</param>
    /// <param name="category">Kategorie slotu</param>
    public Slot(EntityId id, string name, string category = "ComponentSlot") : base(id)
    {
        SlotId = Guid.NewGuid().ToString();
        Name = name;
        Category = category;
    }
}

/// <summary>
/// Stavy životního cyklu slotu.
/// </summary>
public enum SlotState
{
    /// <summary>
    /// Slot byl vytvořen, ale ještě není aktivní.
    /// </summary>
    Created,

    /// <summary>
    /// Slot je aktivní a může přijímat připojení.
    /// </summary>
    Active,

    /// <summary>
    /// Slot je dočasně zakázán.
    /// </summary>
    Disabled,

    /// <summary>
    /// Slot je zastaralý, ale ještě platný.
    /// </summary>
    Deprecated,

    /// <summary>
    /// Slot byl odstraněn.
    /// </summary>
    Removed
}

/// <summary>
//> Typy vazeb pro sloty.
//> - Insert: Vloží entitu do slotu
//> - Replace: Vynechá existující a vloží novou
//> - Extend: Přidá k existujícím
//> - Inject: Injekce závislosti
//> - Override: Přepíše existující
///> - Compose: Kompozice s existujícím
//> - Decorate: Dekorace existujícího
//</summary>
[System.Flags]
public enum SlotBindingType
{
    Insert = 1,
    Replace = 2,
    Extend = 4,
    Inject = 8,
    Override = 16,
    Compose = 32,
    Decorate = 64
}