using VAS.Commands;

namespace VAS.CCL;

/// <summary>
// CCL engine — most mezi textovým rozhraním a Interní Reprezentací.
// Parsované CCL příkazy se překládají na VAS commandy a posílají přes CommandBus.
/// </summary>
public class CclEngine : ICclEngine
{
    private readonly ICommandBus _commandBus;

    public CclEngine(ICommandBus commandBus)
    {
        _commandBus = commandBus ?? throw new ArgumentNullException(nameof(commandBus));
    }

    public async Task<string> ExecuteAsync(string command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command))
            throw new ArgumentException("CCL command cannot be empty.", nameof(command));

        var parsed = CclParser.Parse(command);

        // Přeložit CCL command na VAS GenericCommand a odeslat přes CommandBus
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
}