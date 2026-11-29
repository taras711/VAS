using System;
using System.Collections.Generic;

namespace VAS.Workspace
{
    // Rozhraní pro perspektivu — interpretaci kontextu bez modifikace dat.
    // Perspektiva určuje, jaký aspekt architektury uživatel sleduje.
    public interface IPerspective
    {
        /// <summary>Unikátní ID perspektivy.</summary>
        string PerspectiveId { get; }

        /// <summary>Čitelné jméno perspektivy.</summary>
        string Name { get; }

        /// <summary>Popis perspektivy.</summary>
        string Description { get; }

        /// <summary>Zda je perspektiva vestavěná (built-in).</summary>
        bool IsBuiltIn { get; }

        /// <summary>Entitní typy, které tato perspektiva primárně zobrazuje.</summary>
        IReadOnlyList<string> FocusEntityTypes { get; }

        /// <summary>Vrátí sadu schopností (toolů) relevantních pro tuto perspektivu a kontext.</summary>
        IReadOnlyList<string> GetCapabilitiesForContext(object? context);
    }

    /// <summary>
    /// Standardní vestavěné perspektivy platformy VAS.
    /// </summary>
    public static class StandardPerspectives
    {
        public static IPerspective Architecture { get; } =
            new PerspectiveBase("PERS-ARCH", "Architecture", "Struktura systému, moduly, artifacty, závislosti, hranice, pravidla",
                false,
                new[] { "Project", "Module", "Artifact", "Symbol", "Connection", "Rule" });

        public static IPerspective Development { get; } =
            new PerspectiveBase("PERS-DEV", "Development", "Implementace, artifacty, nody, typy, workflow, zdrojový kód",
                false,
                new[] { "Artifact", "Node", "Type", "Symbol" });

        public static IPerspective Analysis { get; } =
            new PerspectiveBase("PERS-ANALYSIS", "Analysis", "Porozumění, dopad, složitost, závislosti, zdraví architektury",
                false,
                new[] { "Artifact", "Module", "Connection", "Symbol" });

        public static IPerspective Governance { get; } =
            new PerspectiveBase("PERS-GOV", "Governance", "Pravidla, porušení, politiky, audity, validace",
                false,
                new[] { "Rule", "Policy", "AuditRecord" });

        public static IPerspective Operations { get; } =
            new PerspectiveBase("PERS-OPS", "Operations", "Úložiště, verzování, kompilace, import, pluginy, workspace",
                false,
                new[] { "Project", "Module", "Template", "TemplateSet" });

        public static IPerspective Documentation { get; } =
            new PerspectiveBase("PERS-DOC", "Documentation", "Terminologie, vize, navigace, search, health reporty",
                false,
                new[] { "Project", "Module", "Artifact" });

        public static IPerspective Import { get; } =
            new PerspectiveBase("PERS-IMPORT", "Import", "Rekonstrukce architektury z externího kódu",
                false,
                new[] { "Artifact", "Module", "Symbol" });

        public static IPerspective Compilation { get; } =
            new PerspectiveBase("PERS-COMPILE", "Compilation", "Transformace IR do spustitelného kódu",
                false,
                new[] { "Artifact", "Template", "TemplateSet" });
    }

    /// <summary>
    /// Základ pro implementaci perspektivy.
    /// </summary>
    public class PerspectiveBase : IPerspective
    {
        public PerspectiveBase(string perspectiveId, string name, string description = "",
            bool isBuiltIn = false,
            IEnumerable<string>? focusEntityTypes = null)
        {
            PerspectiveId = perspectiveId ?? throw new ArgumentNullException(nameof(perspectiveId));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description ?? string.Empty;
            IsBuiltIn = isBuiltIn;
            FocusEntityTypes = (focusEntityTypes ?? Array.Empty<string>()).ToList().AsReadOnly();
        }

        public string PerspectiveId { get; }
        public string Name { get; }
        public string Description { get; }
        public bool IsBuiltIn { get; }
        public IReadOnlyList<string> FocusEntityTypes { get; }

        public virtual IReadOnlyList<string> GetCapabilitiesForContext(object? context) =>
            Array.Empty<string>();
    }

    /// <summary>
    /// Správce registrovaných perspektiv. Udržuje seznam dostupných perspektiv a aktivní perspektivu.
    /// </summary>
    public sealed class PerspectiveManager
    {
        private readonly Dictionary<string, IPerspective> _perspectives = new();
        private IPerspective? _activePerspective;

        public PerspectiveManager()
        {
            // Registrace vestavěných perspektiv
            foreach (var perspective in new IPerspective[]
            {
                StandardPerspectives.Architecture,
                StandardPerspectives.Development,
                StandardPerspectives.Analysis,
                StandardPerspectives.Governance,
                StandardPerspectives.Operations,
                StandardPerspectives.Documentation,
                StandardPerspectives.Import,
                StandardPerspectives.Compilation
            })
            {
                RegisterPerspective(perspective);
            }

            _activePerspective = StandardPerspectives.Architecture;
        }

        public void RegisterPerspective(IPerspective perspective)
        {
            if (perspective == null) throw new ArgumentNullException(nameof(perspective));
            _perspectives[perspective.PerspectiveId] = perspective;
        }

        public IPerspective? GetPerspective(string perspectiveId) =>
            _perspectives.TryGetValue(perspectiveId, out var p) ? p : null;

        public IPerspective? GetActivePerspective() => _activePerspective;

        public void SetActivePerspective(string perspectiveId)
        {
            var perspective = GetPerspective(perspectiveId) ??
                throw new KeyNotFoundException($"Perspective '{perspectiveId}' not found.");
            _activePerspective = perspective;
        }

        public IEnumerable<IPerspective> GetAllPerspectives() => _perspectives.Values;
    }
}
