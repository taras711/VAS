namespace VAS.Governance;

/// <summary>
/// Režim vymáhání governance — určuje, jak systém reaguje na porušení pravidel.
/// </summary>
public enum EnforcementMode
{
    /// <summary>Pouze hlásí problémy, nikdy neblokuje provedení.</summary>
    Passive,
    /// <summary>Varuje uživatele, ale neblokuje provedení.</summary>
    Interactive,
    /// <summary>Blokuje neplatné operace.</summary>
    Strict,
    /// <summary>Používá organizační politiky, které mohou být povinné.</summary>
    Enterprise,
    /// <summary>Vlastní režim definovaný uživatelem.</summary>
    Custom
}