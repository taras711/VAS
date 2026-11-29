using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VAS.Core.Results;

namespace VAS.Governance;

/// <summary>
/// Validátor provádí kontroly nad entitou a produkuje výsledek validace.
/// Validátory jsou specializované realizační enginy (např. TypeValidator, DependencyValidator, SecurityValidator).
/// </summary>
public interface IValidator
{
    string ValidatorId { get; }
    string Name { get; }
    IEnumerable<ICheck> Checks { get; }
    Task<ValidationResult> ValidateAsync(object context, CancellationToken ct = default);
}

/// <summary>
/// Typové rozhraní pro validátora nad konkrétním typem kontextu.
/// </summary>
public interface IValidator<in TContext> : IValidator
{
    Task<ValidationResult> ValidateAsync(TContext context, CancellationToken ct = default);
}