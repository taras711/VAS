using System.Collections.Generic;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Governance profil — předdefinovaná sada politik, pravidel a vymáhacích režimů.
/// Projekty mohou definovat vlastní profily.
/// </summary>
public class GovernanceProfile
{
    public string ProfileId { get; }
    public string Name { get; }
    public string Description { get; }
    public EnforcementMode EnforcementMode { get; set; } = EnforcementMode.Passive;
    public HashSet<string> EnabledPolicyIds { get; } = new();
    public HashSet<string> DisabledRuleIds { get; } = new();
    public Dictionary<string, ErrorSeverity> RuleSeverityOverrides { get; } = new();
    public bool IsBuiltIn { get; init; }

    public GovernanceProfile(string profileId, string name, string description = "", bool isBuiltIn = false)
    {
        ProfileId = profileId ?? throw new ArgumentNullException(nameof(profileId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        IsBuiltIn = isBuiltIn;
    }

    public static GovernanceProfile Development { get; } =
        new("GOV-PROF-DEV", "Development", "Vývojový profil — pasivní vymáhání, pouze upozornění", true)
        { EnforcementMode = EnforcementMode.Passive };

    public static GovernanceProfile Production { get; } =
        new("GOV-PROF-PROD", "Production", "Produkční profil — striktní vymáhání", true)
        { EnforcementMode = EnforcementMode.Strict };

    public static GovernanceProfile Enterprise { get; } =
        new("GOV-PROF-ENT", "Enterprise", "Podnikový profil — povinné organizační politiky", true)
        { EnforcementMode = EnforcementMode.Enterprise };

    public static GovernanceProfile SecurityHardened { get; } =
        new("GOV-PROF-SEC", "Security Hardened", "Bezpečnostně zpevněný profil — striktní bezpečnostní pravidla", true)
        { EnforcementMode = EnforcementMode.Strict };

    public static GovernanceProfile RegulatedIndustry { get; } =
        new("GOV-PROF-REG", "Regulated Industry", "Pro regulované odvětví — striktní vymáhání a plný audit", true)
        { EnforcementMode = EnforcementMode.Strict };
}