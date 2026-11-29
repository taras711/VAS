using System.Text.Json;
using System.Text.Json.Serialization;
using VAS.Core.Entities;
using VAS.Core.Identity;
using VAS.IR;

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

    /// <summary>
    /// Uloží celý projekt včetně všech vnořených entit jako samostatné soubory <Typ>/<Id>.json.
    /// Každá entita je uložena vlastnímu souboru pro pozdější nezávislé načtení a obnovení referencí.
    /// </summary>
    public async Task SaveProjectAsync(Project project, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        // Uložit projekt s vnořenými kolekcemi, aby v project JSON zůstaly ID dětí
        // (LoadProjectAsync tyto ID použije k načtení canonical verzí z vlastních souborů)
        await SaveAsync(project, ct);

        foreach (var module in project.Modules)
        {
            ct.ThrowIfCancellationRequested();
            await SaveModuleAsync(module, ct);
        }

        foreach (var artifact in project.Artifacts)
        {
            ct.ThrowIfCancellationRequested();
            await SaveArtifactAsync(artifact, ct);
        }
        foreach (var symbol in project.Symbols)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(symbol, ct);
        }
        foreach (var connection in project.Connections)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(connection, ct);
        }
        foreach (var rule in project.Rules)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(rule, ct);
        }
    }

    private async Task SaveModuleAsync(Module module, CancellationToken ct)
    {
        await SaveAsync(module, ct);
        foreach (var artifact in module.Artifacts)
        {
            ct.ThrowIfCancellationRequested();
            await SaveArtifactAsync(artifact, ct);
        }
    }

    private async Task SaveArtifactAsync(Artifact artifact, CancellationToken ct)
    {
        await SaveAsync(artifact, ct);
        foreach (var node in artifact.Nodes)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(node, ct);
        }
        foreach (var symbol in artifact.Symbols)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(symbol, ct);
        }
        foreach (var reference in artifact.References)
        {
            ct.ThrowIfCancellationRequested();
            await SaveAsync(reference, ct);
        }
    }

    /// <summary>
    /// Načte projekt včetně všech vnořených entit a obnoví reference mezi nimi.
    /// Každá entita je načtena ze svého vlastního souboru <Typ>/<Id>.json.
    /// ID vnořených entit se extrahují ze surového project JSON (STJ nepopuluje
    /// getter-only kolekce při deserializaci přes konstruktor).
    /// </summary>
    public async Task<Project?> LoadProjectAsync(Guid projectId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        // Načíst projekt (skalární properties: Id, Name, Description, ModifiedAt atd.)
        var project = await LoadAsync<Project>(projectId, ct);
        if (project == null)
            return null;

        // Načíst surový project JSON pro extrakci ID vnořených entit
        var projectFilePath = GetEntityFilePath("Project", projectId);
        if (!File.Exists(projectFilePath))
            return project;

        var json = await File.ReadAllTextAsync(projectFilePath, ct);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        // Pomocná metoda: extrahovat GUID IDs z JSON pole entit.
        // S CamelCase naming policy se EntityId.Value serializuje jako "value".
        static IEnumerable<Guid> ExtractIds(JsonElement array)
        {
            foreach (var item in array.EnumerateArray())
            {
                if (item.TryGetProperty("id", out var idProp) &&
                    idProp.TryGetProperty("value", out var valueProp) &&
                    Guid.TryParse(valueProp.GetString(), out var guid))
                {
                    yield return guid;
                }
            }
        }

        // Obnovit moduly a jejich artifacty
        if (root.TryGetProperty("modules", out var modulesArray))
        {
            project.Modules.Clear();
            foreach (var moduleId in ExtractIds(modulesArray))
            {
                ct.ThrowIfCancellationRequested();
                var loadedModule = await LoadAsync<Module>(moduleId, ct);
                if (loadedModule == null)
                    continue;

                // Načíst artifacty modulu z jeho vlastního JSON souboru
                var moduleFilePath = GetEntityFilePath("Module", moduleId);
                if (File.Exists(moduleFilePath))
                {
                    var moduleJson = await File.ReadAllTextAsync(moduleFilePath, ct);
                    using var moduleDoc = JsonDocument.Parse(moduleJson);
                    if (moduleDoc.RootElement.TryGetProperty("artifacts", out var artifactArray))
                    {
                        loadedModule.Artifacts.Clear();
                        foreach (var artifactId in ExtractIds(artifactArray))
                        {
                            var loadedArtifact = await LoadArtifactAsync(artifactId, ct);
                            if (loadedArtifact != null)
                                loadedModule.Artifacts.Add(loadedArtifact);
                        }
                    }
                }

                project.Modules.Add(loadedModule);
            }
        }

        // Obnovit projektové artifacty
        if (root.TryGetProperty("artifacts", out var projectArtifactsArray))
        {
            project.Artifacts.Clear();
            foreach (var artifactId in ExtractIds(projectArtifactsArray))
            {
                var loadedArtifact = await LoadArtifactAsync(artifactId, ct);
                if (loadedArtifact != null)
                    project.Artifacts.Add(loadedArtifact);
            }
        }

        // Obnovit symboly
        if (root.TryGetProperty("symbols", out var symbolsArray))
        {
            project.Symbols.Clear();
            foreach (var symbolId in ExtractIds(symbolsArray))
            {
                ct.ThrowIfCancellationRequested();
                var loaded = await LoadAsync<Symbol>(symbolId, ct);
                if (loaded != null)
                    project.Symbols.Add(loaded);
            }
        }

        // Obnovit spojení
        if (root.TryGetProperty("connections", out var connectionsArray))
        {
            project.Connections.Clear();
            foreach (var connectionId in ExtractIds(connectionsArray))
            {
                ct.ThrowIfCancellationRequested();
                var loaded = await LoadAsync<Connection>(connectionId, ct);
                if (loaded != null)
                    project.Connections.Add(loaded);
            }
        }

        // Obnovit pravidla
        if (root.TryGetProperty("rules", out var rulesArray))
        {
            project.Rules.Clear();
            foreach (var ruleId in ExtractIds(rulesArray))
            {
                ct.ThrowIfCancellationRequested();
                var loaded = await LoadAsync<Rule>(ruleId, ct);
                if (loaded != null)
                    project.Rules.Add(loaded);
            }
        }

        return project;
    }

    private async Task<Artifact?> LoadArtifactAsync(Guid artifactId, CancellationToken ct)
    {
        var loaded = await LoadAsync<Artifact>(artifactId, ct);
        if (loaded == null)
            return null;

        var restoredNodes = new List<Node>();
        foreach (var nodeRef in loaded.Nodes)
        {
            ct.ThrowIfCancellationRequested();
            var loadedNode = await LoadAsync<Node>(nodeRef.Id.Value, ct);
            if (loadedNode != null)
                restoredNodes.Add(loadedNode);
        }
        loaded.Nodes.Clear();
        foreach (var n in restoredNodes)
            loaded.Nodes.Add(n);

        var restoredSymbols = new List<Symbol>();
        foreach (var symbolRef in loaded.Symbols)
        {
            ct.ThrowIfCancellationRequested();
            var loadedSymbol = await LoadAsync<Symbol>(symbolRef.Id.Value, ct);
            if (loadedSymbol != null)
                restoredSymbols.Add(loadedSymbol);
        }
        loaded.Symbols.Clear();
        foreach (var s in restoredSymbols)
            loaded.Symbols.Add(s);

        var restoredReferences = new List<Reference>();
        foreach (var referenceRef in loaded.References)
        {
            ct.ThrowIfCancellationRequested();
            var loadedReference = await LoadAsync<Reference>(referenceRef.Id.Value, ct);
            if (loadedReference != null)
                restoredReferences.Add(loadedReference);
        }
        loaded.References.Clear();
        foreach (var r in restoredReferences)
            loaded.References.Add(r);

        return loaded;
    }

    private string GetEntityFilePath(string typeName, Guid id)
    {
        var baseDir = Path.GetDirectoryName(VpfFilePath) ?? AppContext.BaseDirectory;
        var storageDir = Path.Combine(baseDir, "storage", typeName);
        return Path.Combine(storageDir, $"{id:N}.json");
    }

    private static Guid GetEntityId<TEntity>(TEntity entity) where TEntity : class
    {
        var idProperty = entity.GetType().GetProperty("Id");
        if (idProperty != null && idProperty.GetValue(entity) is EntityId entityId)
            return entityId.Value;
        return Guid.NewGuid();
    }
}
