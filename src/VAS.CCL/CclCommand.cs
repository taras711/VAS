namespace VAS.CCL;

/// <summary>
/// Typ CCL akce.
/// </summary>
public enum CclActionType
{
    ContextOpen,
    ContextClose,
    Find,
    Show,
    Do,
    Validate,
    Unknown
}

/// <summary>
/// Sparsovaný CCL (Command Core Layer) příkaz — textový vstup přeložený na strukturovanou podobu.
/// Syntéze: <AKCE> <CÍL> [PODMÍNKY] [DO KONTEXTU]
/// </summary>
public sealed class CclCommand
{
    public string Action { get; set; } = string.Empty;
    public CclActionType ActionType { get; set; } = CclActionType.Unknown;
    public string Target { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public string? EntityName { get; set; }
    public Dictionary<string, string> Conditions { get; } = new();
    public string? ContextEntity { get; set; }
    public string? ContextType { get; set; }
    public string RawCommand { get; set; } = string.Empty;
}