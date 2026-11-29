namespace VAS.Storage;

/// <summary>
/// Úložiště nativního projektového formátu VAS (VPF).
/// </summary>
public interface IVpfStorage : IStorage
{
    string VpfFilePath { get; }
    Task SaveVpfAsync(CancellationToken ct = default);
    Task LoadVpfAsync(CancellationToken ct = default);
}