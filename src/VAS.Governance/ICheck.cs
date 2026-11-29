using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Kontrola vyhodnocuje pravidlo (nebo sadu pravidel) nad kontextem a produkuje výsledek validace.
/// Kontrola je deterministická, opakovatelná a trasovatelná.
/// </summary>
public interface ICheck
{
    string CheckId { get; }
    string Name { get; }
    IRule Rule { get; }
    Task<ValidationResult> EvaluateAsync(object context, CancellationToken ct = default);
}

/// <summary>
/// Typové rozhraní pro kontrolu nad konkrétním typem kontextu.
/// </summary>
public interface ICheck<in TContext> : ICheck
{
    Task<ValidationResult> EvaluateAsync(TContext context, CancellationToken ct = default);
}