using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Abstraktní základ pro governance kontrolu.
/// Kontrola obaluje pravidlo a poskytuje jednotné rozhraní pro jeho vyhodnocení.
/// </summary>
public abstract class CheckBase : ICheck
{
    public string CheckId { get; }
    public string Name { get; }
    public IRule Rule { get; }

    protected CheckBase(string checkId, string name, IRule rule)
    {
        CheckId = checkId ?? throw new ArgumentNullException(nameof(checkId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
    }

    public virtual async Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default)
    {
        return await Rule.EvaluateAsync(context, ct);
    }
}

/// <summary>
/// Typová kontrola pro konkrétní typ kontextu.
/// </summary>
public abstract class CheckBase<TContext> : CheckBase, ICheck<TContext>
{
    protected CheckBase(string checkId, string name, IRule rule) : base(checkId, name, rule) { }

    public new Task<ValidationResult> EvaluateAsync(TContext context, CancellationToken ct = default)
    {
        return Rule.EvaluateAsync(context, ct);
    }
}