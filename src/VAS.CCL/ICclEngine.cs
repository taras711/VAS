namespace VAS.CCL;

/// <summary>
// CCL engine — most mezi textovým rozhraním a Interní Reprezentací.
/// </summary>
public interface ICclEngine
{
    Task<string> ExecuteAsync(string command, CancellationToken ct = default);
}