using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Governance politika — definuje záměr a cíl správy.
/// Politika obsahuje sadu pravidel, která jsou vyhodnocena při kontrole.
/// Politika sama neprovede validaci — to dělají pravidla a kontroly.
/// </summary>
public interface IPolicy
{
    string PolicyId { get; }
    string Name { get; }
    string Description { get; }
    IEnumerable<IRule> Rules { get; }
    bool IsEnabled { get; }
}

/// <summary>
/// Typové rozhraní pro politiku nad konkrétním typem kontextu.
/// </summary>
public interface IPolicy<in TContext> : IPolicy
{
    Task<ValidationResult> EvaluateAsync(TContext context, CancellationToken ct = default);
}