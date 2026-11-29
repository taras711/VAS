using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.IR;

/// <summary>
/// Template je opakovatelná konstrukční logika schopná generovat Internal Representation struktury.
//> Šablony NEgenerují source code přímo - to je zakázaný tok.
//> Správný tok: Template → Internal Representation → Compiler → Source Code.
//</summary>
public sealed class Template : EntityBase
{
    /// <summary>
    /// Identity šablony (identifier must remain immutable).
    /// </summary>
    public string TemplateId { get; set; } = string.Empty;

    /// <summary>
    /// Název šablony (may change).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Verze šablony.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// Autor šablony.
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// Metadata šablony.
    /// </summary>
    public Dictionary<string, object> Metadata { get; } = new();

    /// <summary>
    /// Parametry šablony (injicí při spuštění).
    /// </summary>
    public Dictionary<string, object> Parameters { get; } = new();

    /// <summary>
    /// Plán konstrukce - kroky k provedení.
    /// </summary>
    public List<ConstructionStep> ConstructionPlan { get; } = new();

    /// <summary>
    /// Definice validace - pravidla která musí být splněna.
    /// </summary>
    public List<ValidationRule> ValidationRules { get; } = new();

    /// <summary>
    /// Výstupní definice - co šablona vygeneruje.
    /// </summary>
    public List<OutputDefinition> OutputDefinitions { get; } = new();

    /// <summary>
    /// Závislosti - šablony nebo templateSets, na které šablona odkazuje.
    /// </summary>
    public List<string> Dependencies { get; } = new();

    /// <summary>
    /// Zda šablona podporuje kompozici s jinými šablonami.
    /// </summary>
    public bool SupportsComposition { get; set; } = true;

    /// <summary>
    /// Zda šablona podporuje dědičnost (extenzi) jiných šablon.
    /// </summary>
    public bool SupportsInheritance { get; set; } = true;

    /// <summary>
    /// Lifecycle stav šablony.
    /// </summary>
    public TemplateLifecycleState LifecycleState { get; set; } = TemplateLifecycleState.Draft;

    /// <summary>
    /// Zda šablona proběhla úspěšně při posledním execution.
    /// </summary>
    public bool LastExecutionSuccess { get; set; } = false;

    /// <summary>
    /// Vytvoření nové šablony se základními identifikátory.
    /// </summary>
    /// <param name="id">EntityId šablony</param>
    /// <param name="name">Název šablony</param>
    /// <param name="version">Verze</param>
    /// <param name="author">Autor</param>
    public Template(EntityId id, string name, string version = "1.0", string author = "VAS") : base(id)
    {
        TemplateId = Guid.NewGuid().ToString();
        Name = name;
        Version = version;
        Author = author;
    }

    /// <summary>
    /// Přidá krok do konstrukčního plánu.
    /// </summary>
    /// <param name="step">Konstrukční krok k přidání</param>
    public void AddConstructionStep(ConstructionStep step)
    {
        ConstructionPlan.Add(step);
    }

    /// <summary>
    /// Přidá pravidlo validace.
    /// </summary>
    /// <param name="rule">Přidávané pravidlo validace</param>
    public void AddValidationRule(ValidationRule rule)
    {
        ValidationRules.Add(rule);
    }

    /// <summary>
    /// Přidá definici výstupu.
    /// </summary>
    /// <param name="output">Výstupní definice k přidání</param>
    public void AddOutputDefinition(OutputDefinition output)
    {
        OutputDefinitions.Add(output);
    }

    /// <summary>
    /// Přidá závislost na jiný template nebo templateSet.
    /// </summary>
    /// <param name="dependency">Název závislosti k přidání</param>
    public void AddDependency(string dependency)
    {
        if (!Dependencies.Contains(dependency))
        {
            Dependencies.Add(dependency);
        }
    }

    /// <summary>
    /// Ověření, že šablona je připravena k execution (prochází governance).
    /// </summary>
    /// <returns>True pokud je šablona validní a může být spuštěna</returns>
    public bool IsReadyForExecution()
    {
        // Musí mít alespoň jeden výstupní definici
        if (OutputDefinitions.Count == 0)
        {
            return false;
        }

        // Musí projít validací pravidel
        foreach (var rule in ValidationRules)
        {
            if (!rule.IsSatisfied(this))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>
//> Stavy životního cyklu šablony.
//> </summary>
public enum TemplateLifecycleState
{
    /// <summary>
    //> Draft - šablona je vytvářena, ještě není k použití.
    /// </summary>
    Draft,

    /// <summary>
    //> Ready - šablona je připravena k execution.
    /// </summary>
    Ready,

    /// <summary>
    //> Executing - šablona momentálně běží přes transakce.
    /// </summary>
    Executing,

    /// <summary>
    //> Validating - šablona prochází validací governance.
    /// </summary>
    Validating,

    /// <summary>
    //> Completed - šablona úspěšně dokončila execution.
    /// </summary>
    Completed,

    /// <summary>
    //> Failed - šablona selhala při execution.
    /// </summary>
    Failed
}

/// <summary>
//> Konstrukční krok - jednotlivý krok v plánu šablony.
//> </summary>
public class ConstructionStep
{
    /// <summary>
    //> Název kroku.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    //> Popis kroku.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    //> Typ kroku (createArtifact, createNode, createBinding atd.).
    /// </summary>
    public string StepType { get; set; }

    /// <summary>
    //> Cílový template nebo templateSet pro tento krok.
    /// </summary>
    public string Target { get; set; }

    /// <summary>
    //> Parametry pro tento krok.
    /// </summary>
    public Dictionary<string, object> StepParameters { get; } = new();

    /// <summary>
//> Vytvoření nového konstrukčního kroku.
//> </summary>
    /// <param name="name">Název kroku</param>
    /// <param name="stepType">Typ kroku</param>
    public ConstructionStep(string name, string stepType, string target = "")
    {
        Name = name;
        StepType = stepType;
        Target = target;
    }
}

/// <summary>
//> Pravidlo validace - pravidlo které musí být splněno pro úspěšné execution šablony.
//> </summary>
public class ValidationRule
{
    /// <summary>
    //> Název pravidla.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    //> Popis pravidla.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    //> Typ pravidla (typeCheck, parameterCheck, dependencyCheck atd.).
    /// </summary>
    public string RuleType { get; set; } = string.Empty;

    /// <summary>
    //> Hodnota nebo pattern pro validaci.
    /// </summary>
    public string Pattern { get; set; }

    /// <summary>
//> Zda je pravidla splněno pro danou šablonu.
//> </summary>
    /// <param name="template">Šablona k validaci</param>
    /// <returns>True pokud je pravidla splněna</returns>
    public bool IsSatisfied(Template template)
    {
        // Základní implementace - v reálné by bylo složitější
        return true;
    }

//> Vytvoření nového validace pravidla.
//> </summary>
    /// <param name="name">Název pravidla</param>
    /// <param name="ruleType">Typ pravidla</param>
    /// <param name="pattern">Pattern pro validaci (volitelné)</param>
    public ValidationRule(string name, string ruleType, string pattern = "")
    {
        Name = name;
        RuleType = ruleType;
        Pattern = pattern;
    }
}

/// <summary>
//> Výstupní definice - definice toho, co šablona vygeneruje.
//> </summary>
public class OutputDefinition
{
    /// <summary>
//> Název výstupu.
//> </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
//> Typ výstupu (artifact, node, dependency, binding atd.).
//> </summary>
    public string OutputType { get; set; } = string.Empty;

    /// <summary>
//> Cílový typ, kam výstup patří.
//> </summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>
//> Parametry výstupu.
//> </summary>
    public Dictionary<string, object> OutputParameters { get; } = new();

//> Vytvoření nové výstupní definice.
//> </summary>
    /// <param name="name">Název výstupu</param>
    /// <param name="outputType">Typ výstupu</param>
    /// <param name="targetType">Cílový typ</param>
    public OutputDefinition(string name, string outputType, string targetType)
    {
        Name = name;
        OutputType = outputType;
        TargetType = targetType;
    }
}