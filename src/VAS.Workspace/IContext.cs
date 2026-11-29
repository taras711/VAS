using System;
using System.Collections.Generic;

namespace VAS.Workspace
{
    // Rozhraní pro kontext — primární model interakce uživatele (nikoli soubory/složky).
    // Kontext reprezentuje logický pracovní prostor složený z více architekturálních entit.
    public interface IContext
    {
        /// <summary>Unikátní ID kontextu.</summary>
        string ContextId { get; }

        /// <summary>Čitelné jméno kontextu.</summary>
        string Name { get; }

        /// <summary>Popis kontextu.</summary>
        string Description { get; }

        /// <summary>Kategorie kontextu (Domain, Feature, Workflow, Analysis, Governance, Operations).</summary>
        string Category { get; }

        /// <summary>Seznam architekturálních entit obsažených v kontextu (odkazy, ne vlastníci).</summary>
        IReadOnlyList<object> Entities { get; }

        /// <summary>Metadata kontextu.</summary>
        IDictionary<string, string> Metadata { get; }

        /// <summary>Zda je kontext aktivní.</summary>
        bool IsActive { get; }

        /// <summary>Přidá entitu do kontextu.</summary>
        void AddEntity(object entity);

        /// <summary>Odebere entitu z kontextu.</summary>
        void RemoveEntity(object entity);

        /// <summary>Aktivuje kontext.</summary>
        void Activate();

        /// <summary>Deaktivuje kontext.</summary>
        void Deactivate();
    }

    // Abstraktní základ pro implementaci kontextu.
    public abstract class ContextBase : IContext
    {
        protected ContextBase(string contextId, string name, string description = "", string category = "General")
        {
            ContextId = contextId ?? throw new ArgumentNullException(nameof(contextId));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description ?? string.Empty;
            Category = category ?? "General";
        }

        public string ContextId { get; }
        public string Name { get; }
        public string Description { get; }
        public string Category { get; }

        private readonly List<object> _entities = new();
        public IReadOnlyList<object> Entities => _entities.AsReadOnly();

        public IDictionary<string, string> Metadata { get; } = new Dictionary<string, string>();

        public bool IsActive { get; protected set; }

        public void AddEntity(object entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (!_entities.Contains(entity))
                _entities.Add(entity);
        }

        public void RemoveEntity(object entity) => _entities.Remove(entity);

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;
    }

    // Typový kontext s pevně definovaným typem entit.
    public abstract class ContextBase<TEntity> : ContextBase
    {
        protected ContextBase(string contextId, string name, string description = "", string category = "General")
            : base(contextId, name, description, category) { }

        public new IReadOnlyList<TEntity> Entities =>
            base.Entities.OfType<TEntity>().ToList().AsReadOnly();

        public new void AddEntity(object entity)
        {
            if (entity is TEntity typed)
                base.AddEntity(typed);
        }
    }

    // Správce kontextů. Udržuje zásobník aktivních kontextů a umožňuje přepínání mezi nimi.
    public sealed class ContextManager
    {
        private readonly Dictionary<string, IContext> _contexts = new();
        private readonly Stack<IContext> _contextStack = new();
        private IContext? _currentContext;

        public IContext? CurrentContext => _currentContext;

        public IReadOnlyList<IContext> GetAllContexts() => _contexts.Values.ToList().AsReadOnly();

        public IContext? GetContext(string contextId) =>
            _contexts.TryGetValue(contextId, out var ctx) ? ctx : null;

        public void RegisterContext(IContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            _contexts[context.ContextId] = context;
        }

        public void PushContext(IContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));

            if (_currentContext != null)
            {
                _currentContext.Deactivate();
                _contextStack.Push(_currentContext);
            }

            _currentContext = context;
            _currentContext.Activate();

            if (!_contexts.ContainsKey(context.ContextId))
                _contexts[context.ContextId] = context;
        }

        public IContext? PopContext()
        {
            if (_contextStack.Count == 0)
                return null;

            _currentContext?.Deactivate();
            _currentContext = _contextStack.Pop();
            _currentContext.Activate();
            return _currentContext;
        }

        public void CloseCurrentContext()
        {
            _currentContext?.Deactivate();
            _currentContext = null;
        }

        public bool HasPreviousContext => _contextStack.Count > 0;
    }
}
