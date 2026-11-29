using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VAS.Commands;
using VAS.Core;
using VAS.Core.Results;
using VAS.Governance;
using VAS.Workspace;

namespace VAS.CCL;

/// <summary>
// CCL engine — most mezi textovým rozhraním a Interní Reprezentací.
// Parsované CCL příkazy se překládají na VAS commandy a posílají přes CommandBus,
// nebo se vyřizují přímo přes Workspace/Search/Governance systémy.
// </summary>
public class CclEngine : ICclEngine
{
    private readonly ICommandBus _commandBus;
    private readonly IWorkspace? _workspace;
    private readonly SearchEngine? _searchEngine;
    private readonly IGovernanceSystem? _governance;

    public CclEngine(
        ICommandBus commandBus,
        IWorkspace? workspace = null,
        SearchEngine? searchEngine = null,
        IGovernanceSystem? governance = null)
    {
        _commandBus = commandBus ?? throw new ArgumentNullException(nameof(commandBus));
        _workspace = workspace;
        _searchEngine = searchEngine;
        _governance = governance;
    }

    public async Task<string> ExecuteAsync(string command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command))
            throw new ArgumentException("CCL command cannot be empty.", nameof(command));

        var parsed = CclParser.Parse(command);

        return parsed.ActionType switch
        {
            CclActionType.ContextOpen => ExecuteContextOpen(parsed),
            CclActionType.ContextClose => ExecuteContextClose(),
            CclActionType.Find => await ExecuteFindAsync(parsed, ct),
            CclActionType.Show => ExecuteShow(parsed),
            CclActionType.Do => await ExecuteDoAsync(parsed, ct),
            CclActionType.Validate => await ExecuteValidateAsync(parsed, ct),
            _ => await ExecuteGenericAsync(parsed, ct)
        };
    }

    private string ExecuteContextOpen(CclCommand parsed)
    {
        if (_workspace == null)
            return "CCL chyba: Workspace není k dispozici pro CONTEXT OPEN.";
        if (string.IsNullOrWhiteSpace(parsed.ContextEntity))
            return "CCL chyba: CONTEXT OPEN vyžaduje typ a název entity (např. CONTEXT OPEN artifact UserService).";

        var context = new ContextImpl(
            $"CTX-{parsed.ContextType}-{parsed.ContextEntity}",
            $"{parsed.ContextType} {parsed.ContextEntity}",
            $"Kontext pro {parsed.ContextType} '{parsed.ContextEntity}'",
            "Architecture");

        _workspace.ContextManager.PushContext(context);

        return $"Kontext otevřen: {parsed.ContextType} '{parsed.ContextEntity}'";
    }

    private string ExecuteContextClose()
    {
        if (_workspace == null)
            return "CCL chyba: Workspace není k dispozici pro CONTEXT CLOSE.";

        if (!_workspace.ContextManager.HasPreviousContext)
        {
            _workspace.ContextManager.CloseCurrentContext();
            return "Kontext uzavřen.";
        }

        var previous = _workspace.ContextManager.PopContext();
        return previous != null ? $"Návrat do kontextu: {previous.Name}" : "Kontext uzavřen.";
    }

    private async Task<string> ExecuteFindAsync(CclCommand parsed, CancellationToken ct)
    {
        if (_searchEngine == null)
            return "CCL chyba: Search Engine není k dispozici pro FIND.";

        var query = parsed.Target;
        if (!string.IsNullOrWhiteSpace(parsed.EntityType))
            query = $"{parsed.EntityType} {parsed.Target}";

        var results = await _searchEngine.SearchAsync(query, ct);
        var resultList = results.ToList();

        if (!resultList.Any())
            return $"FIND '{query}': žádné výsledky.";

        var lines = resultList.Select(r => $"  [{r.EntityType}] {r.Name} (relevance: {r.RelevanceScore:F2})");
        return $"FIND '{query}': {resultList.Count} výsledků." + System.Environment.NewLine + string.Join(System.Environment.NewLine, lines);
    }

    private string ExecuteShow(CclCommand parsed)
    {
        if (_searchEngine == null)
            return "CCL chyba: Search Engine není k dispozici pro SHOW.";

        var result = _searchEngine.GetById(parsed.Target) ??
                     _searchEngine.SearchByType(parsed.Target).FirstOrDefault();

        if (result == null)
            return $"SHOW: entity '{parsed.Target}' nebyla nalezena.";

        return $"SHOW {result.EntityType} '{result.Name}':" + System.Environment.NewLine +
            $"  Popis: {result.Description ?? "(žádný)"}" + System.Environment.NewLine +
            $"  Relevance: {result.RelevanceScore:F2}";
    }

    private async Task<string> ExecuteDoAsync(CclCommand parsed, CancellationToken ct)
    {
        var vasCommand = new GenericCommand(
            action: parsed.Action,
            target: parsed.Target,
            conditions: parsed.Conditions,
            contextEntity: parsed.ContextEntity);

        var result = await _commandBus.SendAsync(vasCommand, ct);

        if (result.IsSuccess)
            return $"DO vykonán: {parsed.Action} {parsed.Target}";

        var errors = string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Message}"));
        return $"DO selhal: {errors}";
    }

    private async Task<string> ExecuteValidateAsync(CclCommand parsed, CancellationToken ct)
    {
        if (_governance == null || _workspace == null)
            return "CCL chyba: Governance nebo Workspace není k dispozici pro VALIDATE.";

        var currentProject = _workspace.CurrentProject;
        if (currentProject == null)
            return "VALIDATE chyba: žádný otevřený projekt.";

        var validationResult = await _governance.EvaluateAsync(currentProject, ct: ct);

        if (validationResult.IsSuccess)
            return "VALIDACE: projato (0 chyb).";

        var errors = string.Join("; ", validationResult.Errors.Select(e => $"{e.Code}: {e.Message} ({e.Severity})"));
        return $"VALIDACE: selhalo - {errors}";
    }

    private async Task<string> ExecuteGenericAsync(CclCommand parsed, CancellationToken ct)
    {
        var vasCommand = new GenericCommand(
            action: parsed.Action,
            target: parsed.Target,
            conditions: parsed.Conditions,
            contextEntity: parsed.ContextEntity);

        var result = await _commandBus.SendAsync(vasCommand, ct);

        if (result.IsSuccess)
            return $"CCL vykonán: {parsed.Action} {parsed.Target}";

        var errors = string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Message}"));
        return $"CCL selhal: {errors}";
    }

    private sealed class ContextImpl : ContextBase
    {
        public ContextImpl(string contextId, string name, string description, string category)
            : base(contextId, name, description, category) { }
    }
}
