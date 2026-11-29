using System;

namespace VAS.Plugins;

/// <summary>
/// Výjimka vyvolaná při porušení bezpečnostního kontraktu pluginu nebo selhání v sandboxu.
/// </summary>
public class PluginSecurityException : Exception
{
    public string PluginId { get; }

    public PluginSecurityException(string message, string pluginId, Exception? innerException = null)
        : base(message, innerException)
    {
        PluginId = pluginId ?? string.Empty;
    }
}