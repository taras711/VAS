using System.Text.RegularExpressions;

namespace VAS.CCL;

/// <summary>
/// Pokročilý parser CCL příkazů (SQL-like syntéze).
/// Podporované příkazy:
///   CONTEXT OPEN <typ> <název>        — vstoupí do kontextu entity
///   CONTEXT CLOSE                      — opustí aktuální kontext
///   FIND <typ> [WHERE <podmínky>]      — vyhledá entity dle kritérií
///   SHOW <typ> <název>                 — zobrazí detaily entity
///   DO <akce>                          — provede akci přes Command System + Governance
///   VALIDATE <pravidlo> [IN <obor>]    — spustí validaci pravidla
/// </summary>
public static class CclParser
{
    private static readonly Dictionary<string, CclActionType> ActionMap = new()
    {
        ["FIND"] = CclActionType.Find,
        ["SHOW"] = CclActionType.Show,
        ["DO"] = CclActionType.Do,
        ["VALIDATE"] = CclActionType.Validate,
    };

    public static CclCommand Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("CCL command cannot be empty.", nameof(input));

        var trimmed = input.Trim();
        var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
            throw new ArgumentException("Invalid CCL command format. Expected: <AKCE> <CÍL> [...]");

        var command = new CclCommand
        {
            RawCommand = input,
            Action = parts[0].ToUpperInvariant()
        };

        // Rozlišení akce
        if (ActionMap.TryGetValue(parts[0], out var actionType))
            command.ActionType = actionType;

        // Speciální zpracování pro CONTEXT
        if (parts[0].Equals("CONTEXT", StringComparison.OrdinalIgnoreCase) && parts.Length >= 2)
        {
            var subAction = parts[1].ToUpperInvariant();
            command.Action = $"{parts[0]} {subAction}";
            command.ActionType = subAction switch
            {
                "OPEN" => CclActionType.ContextOpen,
                "CLOSE" => CclActionType.ContextClose,
                _ => CclActionType.Unknown
            };

            if (subAction == "OPEN" && parts.Length >= 4)
            {
                // CONTEXT OPEN <typ> <název>
                command.ContextType = parts[2];
                command.ContextEntity = string.Join(" ", parts.Skip(3));
                command.EntityType = parts[2];
                command.EntityName = string.Join(" ", parts.Skip(3));
            }
            else if (subAction == "CLOSE")
            {
                command.ContextEntity = null;
            }

            return command;
        }

        // Obecné zpracování: <AKCE> <CÍL> [WHERE ...]
        if (parts.Length >= 2)
        {
            command.Target = parts[1];
            command.EntityName = parts[1];
        }

        // Parsování WHERE podmínek
        var whereIndex = Array.IndexOf(parts, "WHERE");
        if (whereIndex >= 0 && whereIndex + 1 < parts.Length)
        {
            var whereClause = string.Join(" ", parts.Skip(whereIndex + 1));
            ParseConditions(whereClause, command.Conditions);
        }

        return command;
    }

    private static void ParseConditions(string whereClause, Dictionary<string, string> conditions)
    {
        var conditionPattern = new Regex(@"(\w+)\s*=\s*(['""]?)(.*?)\2", RegexOptions.IgnoreCase);
        foreach (Match match in conditionPattern.Matches(whereClause))
        {
            conditions[match.Groups[1].Value] = match.Groups[3].Value;
        }
    }
}
