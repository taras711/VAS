using VAS.Core.Entities;
using VAS.Core.Identity;


namespace VAS.IR;

/// <summary>
/// TemplateSet definuje architektoní foundation pro projekty.
//> Poskytuje standardy moduly, governance a výchozí šablony.
/// Šablony nevytvářejí source code - generují Internal Representation struktury.
/// </summary>
public sealed class TemplateSet : EntityBase
{
    /// <summary>
    /// Identity templateSetu (must remain stable).
    /// </summary>
    public string TemplateSetId { get; set; }

    /// <summary>
    /// Název templateSetu (may change).
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Verze templateSetu.
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Autor templateSetu.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// Metadata templateSetu.
    /// </summary>
    public Dictionary<string, object> Metadata { get; } = new();

    /// <summary>
    /// Seznam šablon patřících do tohoto templateSetu.
    /// </summary>
    public List<Template> Templates { get; } = new();

    /// <summary>
    /// Seznam pravidel governance.
    /// </summary>
    public List<Rule> Rules { get; } = new();

    /// <summary>
    /// Výchozí konfigurace (defaults).
    /// </summary>
    public Dictionary<string, object> Defaults { get; } = new();

    /// <summary>
    /// Target profile(s) - cílové cílení pro projekt.
    /// </summary>
    public List<string> TargetProfiles { get; } = new();

    /// <summary>
    /// Module structure definovaná templateSetem.
    /// </summary>
    public string ModuleStructure { get; set; } = string.Empty;

    /// <summary>
    /// Architecture standards definovaná templateSetem.
    /// </summary>
    public string ArchitectureStandards { get; set; } = string.Empty;

    /// <summary>
    /// Zda templateSet generuje source code (FALSE - generuje pouze IR).
    /// </summary>
    public bool GeneratesSourceCode => false;

    /// <summary>
    /// Lifecycle stav templateSetu.
    /// </summary>
    public TemplateSetLifecycleState LifecycleState { get; set; } = TemplateSetLifecycleState.Draft;

    /// <summary>
    /// Vytvoření nového templateSetu se základními identifikátory.
    /// </summary>
    /// <param name="id">EntityId templateSetu</param>
    /// <param name="name">Název templateSetu</param>
    /// <param name="version">Verze</param>
    /// <param name="author">Autor</param>
    public TemplateSet(EntityId id, string name, string version = "1.0", string author = "VAS") : base(id)
    {
        TemplateSetId = Guid.NewGuid().ToString();
        Name = name;
        Version = version;
        Author = author;
    }

    /// <summary>
    /// Přidá šablonu do templateSetu.
    /// </summary>
    /// <param name="template">Šablona k přidání</>
    public void AddTemplate(Template template)
    {
        Templates.Add(template);
        template.Metadata["TemplateSetId"] = TemplateSetId;
    }

    /// <summary>
    /// Přidá pravidlo governance.
    /// </summary>
    /// <param name="rule">Přidávané pravidlo</param>
    public void AddRule(Rule rule)
    {
        Rules.Add(rule);
    }
}

/// <summary>
//> Stavy životního cyklu templateSetu.
//> </summary>
public enum TemplateSetLifecycleState
{
    /// <summary>
    /// Draft stav - šablony se ještě nevytvářejí.
    /// </summary>
    Draft,

    /// <summary>
    /// Active - templateSet je aktivní a může být použit pro vytváření projektů.
    /// </summary>
    Active,

    /// <summary>
    /// Deprecated - zastaralý, ale stále podporovaný pro migrace.
    /// </summary>
    Deprecated,

    /// <summary>
    /// Archivován - odstraněn z aktivního použití.
    /// </summary>
    Archived,

    /// <summary>
    /// Odstraněn - není již k dispozici.
    /// </summary>
    Removed
}