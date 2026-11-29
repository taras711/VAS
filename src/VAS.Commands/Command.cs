namespace VAS.Commands;

/// <summary>
/// Základní nezměnitelný objekt reprezentující záměr modifikace architektury.
/// Prochází Command Systemem → Governance → Transaction → Storage → Runtime IR.
/// </summary>
public abstract class Command
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
    public string CommandType => GetType().Name;

    /// <summary>
    /// Metadata specifická pro tento command (volitelná).
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }
}

/// <summary>
/// Command s očekávaným typem výsledku.
/// </summary>
public abstract class Command<TResult> : Command
{
}

/// <summary>
// Univerzální command pro libovolnou akci (např. z CCL brány).
/// Drží název akce, cíl, volitelné podmínky a kontextovou entitu.
/// </summary>
public sealed class GenericCommand : Command
{
    public string Action { get; }
    public string Target { get; }
    public Dictionary<string, string> Conditions { get; }
    public string? ContextEntity { get; }

    public GenericCommand(string action, string target, Dictionary<string, string>? conditions = null, string? contextEntity = null)
    {
        Action = action ?? throw new ArgumentNullException(nameof(action));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Conditions = conditions ?? new Dictionary<string, string>();
        ContextEntity = contextEntity;
    }
}