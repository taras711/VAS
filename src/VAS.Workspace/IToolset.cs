using System.Collections.Generic;

namespace VAS.Workspace;

/// <summary>
/// Typ schopnosti (capability) exponované toolsetem.
/// </summary>
public enum ToolCapabilityType
{
    Command,
    View,
    Navigation,
    Analysis,
    Generation,
    Inspector,
    Editor,
    Validator,
    Report
}

/// <summary>
/// Jednotlivá schopnost (tool) exponovaná toolsetem. Schopnost sama neprovádí business logiku,
/// ale odkazuje na Command nebo akci, která ji vykoná.
/// </summary>
public class Tool
{
    public string ToolId { get; }
    public string Name { get; }
    public string Description { get; }
    public ToolCapabilityType CapabilityType { get; }
    public string? AssociatedCommandType { get; set; }
    public IReadOnlyList<string> RequiredPermissions { get; }
    public IReadOnlyList<string> ApplicableEntityTypes { get; }
    public IDictionary<string, string> Metadata { get; } = new Dictionary<string, string>();
    public bool IsEnabled { get; set; } = true;
    public bool IsVisible { get; set; } = true;

    public Tool(string toolId, string name, string description = "", ToolCapabilityType capabilityType = ToolCapabilityType.Command,
        IEnumerable<string>? requiredPermissions = null, IEnumerable<string>? applicableEntityTypes = null)
    {
        ToolId = toolId ?? throw new ArgumentNullException(nameof(toolId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        CapabilityType = capabilityType;
        RequiredPermissions = (requiredPermissions ?? Array.Empty<string>()).ToList().AsReadOnly();
        ApplicableEntityTypes = (applicableEntityTypes ?? Array.Empty<string>()).ToList().AsReadOnly();
    }
}

/// <summary>
/// Rozhraní pro toolset — sadu schopností dostupných v konkrétním kontextu.
/// Toolsety jsou dynamicky resolvovány z kontextu, perspektivy, výběru a oprávnění.
/// </summary>
public interface IToolset
{
    string ToolsetId { get; }
    string Name { get; }
    string Description { get; }
    IReadOnlyList<Tool> Tools { get; }
    IReadOnlyList<string> Conditions { get; }
    bool IsApplicable(object? context, object? selection);
    Tool? GetTool(string toolId);
}

/// <summary>
/// Abstraktní základ pro implementaci toolsetu.
/// </summary>
public abstract class ToolsetBase : IToolset
{
    protected ToolsetBase(string toolsetId, string name, string description = "",
        IEnumerable<string>? conditions = null)
    {
        ToolsetId = toolsetId ?? throw new ArgumentNullException(nameof(toolsetId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        Conditions = (conditions ?? Array.Empty<string>()).ToList().AsReadOnly();
    }

    public string ToolsetId { get; }
    public string Name { get; }
    public string Description { get; }
    public IReadOnlyList<string> Conditions { get; }

    private readonly List<Tool> _tools = new();
    public IReadOnlyList<Tool> Tools => _tools.AsReadOnly();

    protected void AddTool(Tool tool) => _tools.Add(tool);

    public virtual bool IsApplicable(object? context, object? selection) => true;

    public Tool? GetTool(string toolId) =>
        Tools.FirstOrDefault(t => t.ToolId == toolId);
}

/// <summary>
/// Předdefinované toolsety pro běžné perspektivy a kontexty.
/// </summary>
public static class StandardToolsets
{
    public static IToolset ArchitectureToolset { get; } = new ArchitectureToolsetImpl();
    public static IToolset DevelopmentToolset { get; } = new DevelopmentToolsetImpl();
    public static IToolset AnalysisToolset { get; } = new AnalysisToolsetImpl();
    public static IToolset GovernanceToolset { get; } = new GovernanceToolsetImpl();
    public static IToolset OperationsToolset { get; } = new OperationsToolsetImpl();

    private sealed class ArchitectureToolsetImpl : ToolsetBase
    {
        public ArchitectureToolsetImpl() : base("TOOLSET-ARCH", "Architecture Toolset", "Architektura-focused schopnosti")
        {
            AddTool(new Tool("TOOL-CREATE-MODULE", "Create Module", "Vytvořit nový modul", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Project" }));
            AddTool(new Tool("TOOL-CREATE-ARTIFACT", "Create Artifact", "Vytvořit nový artifact", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Module" }));
            AddTool(new Tool("TOOL-CREATE-DEPENDENCY", "Create Dependency", "Vytvořit závislost mezi entitami", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Artifact", "Module" }));
            AddTool(new Tool("TOOL-ANALYZE-BOUNDARIES", "Analyze Boundaries", "Analyzovat hranice modulu", ToolCapabilityType.Analysis,
                applicableEntityTypes: new[] { "Module" }));
        }
    }

    private sealed class DevelopmentToolsetImpl : ToolsetBase
    {
        public DevelopmentToolsetImpl() : base("TOOLSET-DEV", "Development Toolset", "Implementace-focused schopnosti")
        {
            AddTool(new Tool("TOOL-CREATE-NODE", "Create Node", "Vytvořit nový uzel", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Artifact" }));
            AddTool(new Tool("TOOL-CREATE-WORKFLOW", "Create Workflow", "Vytvořit nový workflow", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Artifact" }));
            AddTool(new Tool("TOOL-GENERATE-TYPES", "Generate Types", "Vygenerovat typy z IR", ToolCapabilityType.Generation,
                applicableEntityTypes: new[] { "Artifact" }));
        }
    }

    private sealed class AnalysisToolsetImpl : ToolsetBase
    {
        public AnalysisToolsetImpl() : base("TOOLSET-ANALYSIS", "Analysis Toolset", "Schopnosti pro analýzu architektury")
        {
            AddTool(new Tool("TOOL-IMPACT-ANALYSIS", "Impact Analysis", "Analýza dopadu změny", ToolCapabilityType.Analysis,
                applicableEntityTypes: new[] { "Artifact", "Module" }));
            AddTool(new Tool("TOOL-DEPENDENCY-ANALYSIS", "Dependency Analysis", "Analýza závislostí", ToolCapabilityType.Analysis,
                applicableEntityTypes: new[] { "Module" }));
            AddTool(new Tool("TOOL-HEALTH-ANALYSIS", "Health Analysis", "Zdraví architektury", ToolCapabilityType.Analysis,
                applicableEntityTypes: new[] { "Project" }));
        }
    }

    private sealed class GovernanceToolsetImpl : ToolsetBase
    {
        public GovernanceToolsetImpl() : base("TOOLSET-GOV", "Governance Toolset", "Schopnosti pro validaci a audit")
        {
            AddTool(new Tool("TOOL-RUN-VALIDATION", "Run Validation", "Spustit validaci pravidel", ToolCapabilityType.Validator,
                applicableEntityTypes: new[] { "Project", "Module" }));
            AddTool(new Tool("TOOL-INSPECT-VIOLATIONS", "Inspect Violations", "Prozkoumat porušení pravidel", ToolCapabilityType.Inspector,
                applicableEntityTypes: new[] { "Project" }));
            AddTool(new Tool("TOOL-APPLY-REPAIRS", "Apply Repairs", "Aplikovat opravy", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Project" }));
        }
    }

    private sealed class OperationsToolsetImpl : ToolsetBase
    {
        public OperationsToolsetImpl() : base("TOOLSET-OPS", "Operations Toolset", "Schopnosti pro provoz a kompilaci")
        {
            AddTool(new Tool("TOOL-COMPILE-PROJECT", "Compile Project", "Kompilovat projekt", ToolCapabilityType.Command,
                applicableEntityTypes: new[] { "Project" }));
            AddTool(new Tool("TOOL-INSTALL-PLUGIN", "Install Plugin", "Nainstalovat plugin", ToolCapabilityType.Command,
                requiredPermissions: new[] { "InstallPlugin" }));
        }
    }
}

/// <summary>
/// Správce toolsetů. Udržuje registrované toolsety a resolvuje aplikovatelné toolsety
/// pro daný kontext, perspektivu, výběr a oprávnění.
/// </summary>
public sealed class ToolsetManager
{
    private readonly Dictionary<string, IToolset> _toolsets = new();

    public ToolsetManager()
    {
        foreach (var ts in new IToolset[]
        {
            StandardToolsets.ArchitectureToolset,
            StandardToolsets.DevelopmentToolset,
            StandardToolsets.AnalysisToolset,
            StandardToolsets.GovernanceToolset,
            StandardToolsets.OperationsToolset
        })
        {
            RegisterToolset(ts);
        }
    }

    public void RegisterToolset(IToolset toolset)
    {
        if (toolset == null) throw new ArgumentNullException(nameof(toolset));
        _toolsets[toolset.ToolsetId] = toolset;
    }

    public IToolset? GetToolset(string toolsetId) =>
        _toolsets.TryGetValue(toolsetId, out var ts) ? ts : null;

    public IEnumerable<IToolset> GetAllToolsets() => _toolsets.Values;

    public IEnumerable<IToolset> GetApplicableToolsets(object? context, object? selection)
    {
        foreach (var ts in _toolsets.Values)
        {
            if (ts.IsApplicable(context, selection))
                yield return ts;
        }
    }

    public IEnumerable<Tool> GetAvailableTools(object? context, object? selection)
    {
        foreach (var ts in GetApplicableToolsets(context, selection))
        {
            foreach (var tool in ts.Tools)
            {
                if (tool.IsEnabled && tool.IsVisible)
                    yield return tool;
            }
        }
    }

    public void UnregisterToolset(string toolsetId) => _toolsets.Remove(toolsetId);
}