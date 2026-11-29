namespace VAS.CCL;

/// <summary>
/// Sparsovaný CCL (Command Core Layer) příkaz — textový vstup přeložený na strukturovanou podobu.
/// Syntéze: <AKCE> <CÍL> [PODMÍNKY] [DO KONTEXTU]
/// </summary>
public sealed class CclCommand
{
    public string Action { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public Dictionary<string, string> Conditions { get; } = new();
    public string? ContextEntity { get; set; }
    public string RawCommand { get; set; } = string.Empty;
}