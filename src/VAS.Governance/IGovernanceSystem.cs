using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Hlavní rozhraní Governance systému.
/// Orchestruje Politika → Pravidlo → Kontrola → Výsledek validace → Vymáhání → Audit → Reporting.
/// Žádná úprava architektury neobchází Governance systém.
/// </summary>
public interface IGovernanceSystem
{
    /// <summary>
    /// Vyhodnotí sadu politik nad kontextem a vrátí agregovaný výsledek validace.
    /// </summary>
    Task<ValidationResult> EvaluateAsync(object context, IEnumerable<IPolicy>? policies = null, CancellationToken ct = default);

    /// <summary>
    /// Vynutí výsledek validace dle zadaného režimu vymáhání a vrátí akci, která má být provedena.
    /// </summary>
    EnforcementAction Enforce(ValidationResult result, EnforcementMode mode);

    /// <summary>
    /// Zaregistruje auditní záznam.
    /// </summary>
    void RecordAudit(AuditRecord record);

    /// <summary>
    /// Vrátí všechny auditní záznamy.
    /// </summary>
    IEnumerable<AuditRecord> GetAuditRecords();

    /// <summary>
    /// Vrátí governance profil podle ID.
    /// </summary>
    GovernanceProfile? GetProfile(string profileId);

    /// <summary>
    /// Nastaví aktivní profil pro aktuální kontext.
    /// </summary>
    void SetActiveProfile(string profileId);

    /// <summary>
    /// Vrátí aktuálně aktivní profil.
    /// </summary>
    GovernanceProfile? GetActiveProfile();
}