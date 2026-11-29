namespace VAS.Core.Results;

/// <summary>
/// Chybový záznam s kódem, zprávou a závažností.
/// </summary>
public sealed record Error(string Code, string Message, ErrorSeverity Severity = ErrorSeverity.Error);

/// <summary>
/// Závažnost chyby / porušení pravidla.
/// </summary>
public enum ErrorSeverity
{
    Info,
    Warning,
    Error,
    Critical
}