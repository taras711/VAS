namespace VAS.Plugins;

/// <summary>
/// Oprávnění, která plugin může deklarovat dle specifikace 30_Plugin_Contract.md — Sekce 7.
/// </summary>
public enum Permission
{
    ModifyProject,
    DeleteArtifact,
    InstallPlugin,
    ExecuteImport,
    PerformMigration,
    ReadAllIR,
    WriteIR,
    AccessStorage,
    AccessNetwork
}