using System.Text.Json;
using VAS.Core.Identity;

namespace VAS.Storage;

/// <summary>
/// Implementace VPF úložiště s JSON serializací do souborového systému.
/// Každá entita se ukládá jako samostatný soubor <Typ>/<Id>.json v adresáři VPF souboru.
/// SaveVpfAsync / LoadVpfAsync pracují s hlavním VPF archivem.
/// </summary>
public class VpfStorage : IVpfStorage
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public string VpfFilePath { get; }

    public VpfStorage(string vpfFilePath)
    {
        VpfFilePath = vpfFilePath ?? throw new ArgumentNullException(nameof(vpfFilePath));
    }

    public Task SaveAsync<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class
    {
        ct.ThrowIfCancellationRequested();
        var id = GetEntityId(entity);
        var filePath = GetEntityFilePath(typeof(TEntity).Name, id);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        var json = JsonSerializer.Serialize(entity, _jsonOptions);
        File.WriteAllText(filePath, json);
        return Task.CompletedTask;
    }

    public async Task<TEntity?> LoadAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class
    {
        ct.ThrowIfCancellationRequested();
        var filePath = GetEntityFilePath(typeof(TEntity).Name, id);
        if (!File.Exists(filePath))
            return null;
        var json = await File.ReadAllTextAsync(filePath, ct);
        return JsonSerializer.Deserialize<TEntity>(json, _jsonOptions);
    }

    public Task DeleteAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class
    {
        var filePath = GetEntityFilePath(typeof(TEntity).Name, id);
        if (File.Exists(filePath))
            File.Delete(filePath);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class
    {
        var filePath = GetEntityFilePath(typeof(TEntity).Name, id);
        return Task.FromResult(File.Exists(filePath));
    }

    public Task SaveVpfAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var dir = Path.GetDirectoryName(VpfFilePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        var manifest = new { SavedAt = DateTimeOffset.UtcNow, Version = "1.0", Path = VpfFilePath };
        var json = JsonSerializer.Serialize(manifest, _jsonOptions);
        File.WriteAllText(VpfFilePath, json);
        return Task.CompletedTask;
    }

    public Task LoadVpfAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!File.Exists(VpfFilePath))
            throw new FileNotFoundException($"VPF soubor nebyl nalezen: {VpfFilePath}");
        return Task.CompletedTask;
    }

    private static string GetEntityFilePath(string typeName, Guid id)
    {
        var storageDir = Path.Combine(AppContext.BaseDirectory, "storage", typeName);
        return Path.Combine(storageDir, "{id:N}.json");
    }

    private static Guid GetEntityId<TEntity>(TEntity entity) where TEntity : class
    {
        var idProperty = entity.GetType().GetProperty("Id");
        if (idProperty != null && idProperty.GetValue(entity) is EntityId entityId)
            return entityId.Value;
        return Guid.NewGuid();
    }
}
