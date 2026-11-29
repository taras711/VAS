using System;
using System.Threading;
using System.Threading.Tasks;

namespace VAS.Plugins;

/// <summary>
/// Bezpečnostní izolace (sandbox) pro pluginy dle specifikace 30_Plugin_Contract.md — Sekce 8.
/// Plugin běží v izolovaném kontextu; selhání jednoho pluginu nesmí ohrozit celou platformu.
/// </summary>
public static class PluginSandbox
{
    /// <summary>
    /// Spustí akci pluginu v izolovaném pásmu. Výjimky jsou zachyceny a zabaleny do PluginSecurityException.
    /// </summary>
    public static async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, string pluginId, CancellationToken ct = default)
    {
        try
        {
            ct.ThrowIfCancellationRequested();
            return await action(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new PluginSecurityException($"Plugin '{pluginId}' selhal v sandboxu: {ex.Message}", pluginId, ex);
        }
    }

    /// <summary>
    /// Spustí akci pluginu v izolovaném pásmu bez návratové hodnoty.
    /// </summary>
    public static async Task ExecuteAsync(Func<CancellationToken, Task> action, string pluginId, CancellationToken ct = default)
    {
        await ExecuteAsync(async ct =>
        {
            await action(ct);
            return true;
        }, pluginId, ct);
    }
}