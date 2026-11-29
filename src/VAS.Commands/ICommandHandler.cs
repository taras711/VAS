namespace VAS.Commands;

/// <summary>
/// Obsluha commandu — vstupní bod pro konkrétní typ modifikace.
/// </summary>
public interface ICommandHandler<in TCommand> where TCommand : Command
{
    Task<CommandResult> HandleAsync(TCommand command, CancellationToken ct = default);
}

/// <summary>
/// Obsluha commandu s typovým výsledkem.
/// </summary>
public interface ICommandHandler<in TCommand, TResult> where TCommand : Command<TResult>
{
    Task<CommandResult<TResult>> HandleAsync(TCommand command, CancellationToken ct = default);
}