namespace VAS.CCL;

/// <summary>
/// Jednoduchý parser CCL příkazů (SQL-like syntéze).
/// Příklad: CONTEXT OPEN artifact UserService
/// </summary>
public static class CclParser
{
    public static CclCommand Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("CCL command cannot be empty.", nameof(input));

        var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
            throw new ArgumentException("Invalid CCL command format. Expected: <AKCE> <CÍL> [...]");

        return new CclCommand
        {
            Action = parts[0].ToUpperInvariant(),
            Target = parts[1],
            RawCommand = input
        };
    }
}