namespace VAS.Commands;

/// <summary>
/// Command Bus — jediný vstup pro odesílání commandů do Command Systemu.
/// </summary>
public interface ICommandBus
{
    Task<CommandResult> SendAsync(Command command, CancellationToken ct = default);
    Task<CommandResult<TResult>> SendAsync<TResult>(Command<TResult> command, CancellationToken ct = default);
}