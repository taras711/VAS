using System.Collections.Generic;

namespace VAS.Workspace;

/// <summary>
/// Typ vizuálního pohledu v Workspace.
/// </summary>
public enum ViewType
{
    Tree,
    Graph,
    Table,
    Diagram,
    Source,
    VisualDesigner,
    Workflow,
    Timeline,
    Inspector,
    Matrix,
    Dashboard
}

/// <summary>
/// Rozšíření existujícího IView o ViewType, kontext, perspektivu a filtry.
/// </summary>
public interface IView
{
    /// <summary>Unikátní ID pohledu.</summary>
    string ViewId { get; }

    /// <summary>Čitelné jméno pohledu.</summary>
    string Name { get; }

    /// <summary>Typ pohledu (Tree, Graph, Table atd.).</summary>
    ViewType ViewType { get; }

    /// <summary>Kontext, ke kterému pohled patří.</summary>
    IContext? Context { get; }

    /// <summary>Perspektiva, která ovlivňuje interpretaci dat v pohledu.</summary>
    IPerspective? Perspective { get; }

    /// <summary>Filtry aplikované na zobrazovaná data.</summary>
    IReadOnlyList<string> Filters { get; }

    /// <summary>Stav výběru v pohledu.</summary>
    object? Selection { get; set; }

    /// <summary>Metadata pohledu.</summary>
    IDictionary<string, string> Metadata { get; }

    /// <summary>Zda je pohled aktivní.</summary>
    bool IsActive { get; }

    /// <summary>Aktivuje pohled (zobrazení uživateli).</summary>
    void Activate();

    /// <summary>Deaktivuje pohled.</summary>
    void Deactivate();

    /// <summary>Obnoví obsah pohledu z datové zdroje (Runtime IR).</summary>
    void Refresh();
}

/// <summary>
/// Abstraktní základ pro implementaci pohledu.
/// </summary>
public abstract class ViewBase : IView
{
    protected ViewBase(string viewId, string name, ViewType viewType, IContext? context = null,
        IPerspective? perspective = null, IEnumerable<string>? filters = null)
    {
        ViewId = viewId ?? throw new ArgumentNullException(nameof(viewId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ViewType = viewType;
        Context = context;
        Perspective = perspective;
        Filters = (filters ?? Array.Empty<string>()).ToList().AsReadOnly();
    }

    public string ViewId { get; }
    public string Name { get; }
    public ViewType ViewType { get; }
    public IContext? Context { get; }
    public IPerspective? Perspective { get; }
    public IReadOnlyList<string> Filters { get; }
    public object? Selection { get; set; }
    public IDictionary<string, string> Metadata { get; } = new Dictionary<string, string>();
    public bool IsActive { get; protected set; }

    public virtual void Activate() => IsActive = true;
    public virtual void Deactivate() => IsActive = false;
    public virtual void Refresh() { }
}

/// <summary>
/// Správce pohledů. Udržuje registrované pohledy a aktivní pohled.
/// </summary>
public sealed class ViewManager
{
    private readonly Dictionary<string, IView> _views = new();
    private IView? _activeView;

    public IView? ActiveView => _activeView;

    public IReadOnlyList<IView> GetAllViews() => _views.Values.ToList().AsReadOnly();

    public IView? GetView(string viewId) =>
        _views.TryGetValue(viewId, out var v) ? v : null;

    public void RegisterView(IView view)
    {
        if (view == null) throw new ArgumentNullException(nameof(view));
        _views[view.ViewId] = view;
    }

    public void SetActiveView(string viewId)
    {
        var view = GetView(viewId) ??
            throw new KeyNotFoundException($"View '{viewId}' not found.");

        _activeView?.Deactivate();
        _activeView = view;
        _activeView.Activate();
    }

    public void UnregisterView(string viewId)
    {
        if (_views.Remove(viewId) && _activeView?.ViewId == viewId)
        {
            _activeView.Deactivate();
            _activeView = null;
        }
    }
}