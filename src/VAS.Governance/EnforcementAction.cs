namespace VAS.Governance;

/// <summary>
/// Akce vymáhání governance — co systém provede při detekci porušení.
/// </summary>
public enum EnforcementAction
{
    /// <summary>Povolit operaci i přes porušení (pouze v pasivním režimu).</summary>
    Allow,
    /// <summary>Varovat uživatele, ale umožnit operaci.</summary>
    Warn,
    /// <summary>Zablokovat operaci.</summary>
    Block,
    /// <summary>Opravit problém automaticky nebo navrhnout opravu.</summary>
    Repair,
    /// <summary>Předat questões nadřízenému nebo auditu.</summary>
    Escalate
}