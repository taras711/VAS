using VAS.Core.Entities;
using VAS.Core.Identity;
using VAS.Core.Results;
using VAS.Governance;
using VAS.Workspace;

namespace VAS.Commands;

/// <summary>
/// Implementace Command Busu — registruje hanldery a dispatchuje commandy přes reflexi.
/// Každý modifikační command prochází Governance Systemem před exekucí dle principu CC5 — Governance First.
/// Všechny commandy automaticky zaznamenávají provenance informace o původu úpravy
/// a change záznamy pro verzovací systém.
/// </summary>
public sealed class CommandBus : ICommandBus
{
    private readonly Dictionary<Type, object> _handlers = new();
    private readonly IRuleEngine _ruleEngine;
    private readonly IWorkspace _workspace;
    private readonly IGovernanceSystem _governance;

    public CommandBus(IRuleEngine ruleEngine, IWorkspace workspace, IGovernanceSystem? governance = null)
    {
        _ruleEngine = ruleEngine;
        _workspace = workspace;
        _governance = governance ?? new GovernanceSystem(ruleEngine);
    }

    public void RegisterHandler<TCommand>(ICommandHandler<TCommand> handler) where TCommand : Command
    {
        _handlers[typeof(TCommand)] = handler;
    }

    public async Task<CommandResult> SendAsync(Command command, CancellationToken ct = default)
    {
        // Governance validation: every modificational command must pass rule evaluation before execution
        await EvaluateGovernanceAsync(command, ct);

        // Track provenance: every command executed through CommandBus receives provenance tracking
        // Add provenance record to the entity that this command modifies
        // We use the command's Metadata to store provenance-related information
        if (command.Metadata == null)
        {
            command.Metadata = new Dictionary<string, string>();
        }
        command.Metadata["Origin"] = "CommandSystem";
        command.Metadata["ExecutionType"] = "CommandExecution:" + command.CommandType;

        if (_handlers.TryGetValue(command.GetType(), out var rawHandler))
        {
            var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());
            var handleMethod = handlerType.GetMethod("HandleAsync");
            var task = (Task<CommandResult>)handleMethod.Invoke(rawHandler, new object[] { command, ct })!;
            return await task;
        }

        return CommandResult.Failure(new Error("HandlerNotFound", $"No handler registered for {command.CommandType}"));
    }

    public Task<CommandResult<TResult>> SendAsync<TResult>(Command<TResult> command, CancellationToken ct = default)
    {
        // Governance validation: every modificational command must pass rule evaluation before execution
        // Execute governance synchronously to avoid async complexity in this method
        EvaluateGovernanceAsync(command, ct).GetAwaiter().GetResult();

        // Track provenance: every command executed through CommandBus receives provenance tracking
        if (command.Metadata == null)
        {
            command.Metadata = new Dictionary<string, string>();
        }
        command.Metadata["Origin"] = "CommandSystem";
        command.Metadata["ExecutionType"] = "CommandExecution:" + command.CommandType;

        if (_handlers.TryGetValue(command.GetType(), out var rawHandler))
        {
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));
            var handleMethod = handlerType.GetMethod("HandleAsync");
            var task = (Task<CommandResult<TResult>>)handleMethod.Invoke(rawHandler, new object[] { command, ct })!;
            return task;
        }

        return Task.FromResult(CommandResult<TResult>.Failure(new Error("HandlerNotFound", $"No handler registered for {command.CommandType}")));
    }

    private async Task EvaluateGovernanceAsync(Command command, CancellationToken ct = default)
    {
        var currentProject = _workspace.CurrentProject;
        if (currentProject == null)
        {
            // No project open — skip governance validation (or could warn, but cannot validate without context)
            return;
        }

        // Vyhodnotí se přes IGovernanceSystem místo hardcoded pravidel
        var result = await _governance.EvaluateAsync(currentProject, ct: ct);

        if (!result.IsSuccess)
        {
            var action = _governance.Enforce(result, _governance.GetActiveProfile()?.EnforcementMode ?? EnforcementMode.Passive);
            if (action == EnforcementAction.Block)
            {
                throw new InvalidOperationException($"Governance validation failed: {string.Join("; ", result.Errors.Select(e => e.Message))}");
            }
            // V pasivním/interaktivním režimu se varuje, ale neblokuje (prozatím pouze protokolováno přes audit v GovernanceSystemu)
        }
    }
}