using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Výchozí implementace Governance systému dle specifikace 14_Governance_System.md.
/// </summary>
public sealed class GovernanceSystem : IGovernanceSystem
{
    private readonly IRuleEngine _ruleEngine;
    private readonly List<AuditRecord> _auditRecords = new();
    private readonly Dictionary<string, GovernanceProfile> _profiles = new();
    private GovernanceProfile? _activeProfile;

    public GovernanceSystem(IRuleEngine ruleEngine)
    {
        _ruleEngine = ruleEngine ?? throw new ArgumentNullException(nameof(ruleEngine));

        // Registrace předdefinovaných profilů
        foreach (var profile in new[]
        {
            GovernanceProfile.Development,
            GovernanceProfile.Production,
            GovernanceProfile.Enterprise,
            GovernanceProfile.SecurityHardened,
            GovernanceProfile.RegulatedIndustry
        })
        {
            _profiles[profile.ProfileId] = profile;
        }

        _activeProfile = GovernanceProfile.Development;
    }

    public async Task<ValidationResult> EvaluateAsync(object context, IEnumerable<IPolicy>? policies = null, CancellationToken ct = default)
    {
        var rules = new List<IRule>();

        if (policies != null)
        {
            foreach (var policy in policies)
            {
                if (policy.IsEnabled)
                {
                    foreach (var rule in policy.Rules)
                        rules.Add(rule);
                }
            }
        }
        else
        {
            // Pokud nejsou zadány konkrétní politiky, použijeme výchozí sadu pravidel
            // odpovídající aktuálně aktivnímu profilu (ve výchozím stavu développement).
            rules.Add(new NoCircularDependenciesRule());
            rules.Add(new NamingConventionRule());
            rules.Add(new NoUiToInfrastructureRule());
        }

        ct.ThrowIfCancellationRequested();
        var result = await _ruleEngine.EvaluateAsync(rules, context, ct);

        // Záznam auditu
        RecordAudit(new AuditRecord
        {
            Action = "Evaluate",
            Result = result,
            Reason = "Governance evaluation",
            Metadata = new Dictionary<string, string>
            {
                ["ContextType"] = context?.GetType().Name ?? "null",
                ["PolicyCount"] = (policies?.Count() ?? 0).ToString(),
                ["RuleCount"] = rules.Count.ToString()
            }
        });

        return result;
    }

    public EnforcementAction Enforce(ValidationResult result, EnforcementMode mode)
    {
        if (result.IsSuccess)
            return EnforcementAction.Allow;

        var maxSeverity = result.Errors
            .Select(e => (int)e.Severity)
            .DefaultIfEmpty((int)ErrorSeverity.Info)
            .Max();
        var severity = (ErrorSeverity)maxSeverity;

        return mode switch
        {
            EnforcementMode.Passive => EnforcementAction.Allow,
            EnforcementMode.Interactive => severity >= ErrorSeverity.Error ? EnforcementAction.Warn : EnforcementAction.Allow,
            EnforcementMode.Strict => severity >= ErrorSeverity.Warning ? EnforcementAction.Block : EnforcementAction.Allow,
            EnforcementMode.Enterprise => severity >= ErrorSeverity.Info ? EnforcementAction.Block : EnforcementAction.Allow,
            EnforcementMode.Custom => EnforcementAction.Warn,
            _ => EnforcementAction.Allow
        };
    }

    public void RecordAudit(AuditRecord record)
    {
        if (record == null) throw new ArgumentNullException(nameof(record));
        _auditRecords.Add(record);
    }

    public IEnumerable<AuditRecord> GetAuditRecords() => _auditRecords;

    public GovernanceProfile? GetProfile(string profileId) =>
        _profiles.TryGetValue(profileId, out var profile) ? profile : null;

    public void SetActiveProfile(string profileId)
    {
        var profile = GetProfile(profileId) ?? throw new KeyNotFoundException($"Governance profile '{profileId}' not found.");
        _activeProfile = profile;
    }

    public GovernanceProfile? GetActiveProfile() => _activeProfile;
}