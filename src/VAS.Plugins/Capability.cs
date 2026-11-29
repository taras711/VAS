namespace VAS.Plugins;

/// <summary>
/// Schopnosti, které plugin může registrovat dle specifikace 30_Plugin_Contract.md — Sekce 6.
/// </summary>
public enum Capability
{
    Command,
    Handler,
    Validator,
    Rule,
    ViewType,
    Renderer,
    SearchProvider,
    Importer,
    Compiler,
    Template
}