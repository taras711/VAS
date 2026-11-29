using System.Collections.Generic;
using VAS.Core.Results;
using VAS.Core.Identity;

namespace VAS.Governance;

/// <summary>
/// Auditní záznam governance — zachycuje kdo, kdy, co, proč a výsledek.
/// Auditní záznamy musí přežít uložení, načtení, import a migraci.
/// </summary>
public class AuditRecord
{
    public Guid AuditId { get; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
    public string? Actor { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? TargetEntityId { get; set; }
    public string? TargetEntityType { get; set; }
    public ValidationResult Result { get; set; } = ValidationResult.Success();
    public string Reason { get; set; } = string.Empty;
    public Dictionary<string, string>? Metadata { get; set; }
}