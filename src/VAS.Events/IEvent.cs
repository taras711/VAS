namespace VAS.Events;

/// <summary>
/// Značkovací rozhraní pro události v Event Systemu.
/// Události propojují subsystémy asynchronně bez přímých závislostí.
/// </summary>
public interface IEvent
{
    Guid EventId { get; }
    DateTimeOffset Timestamp { get; }
}

/// <summary>
/// Základní implementace události s automatickým EventId a časovým razítkem.
/// </summary>
public abstract class EventBase : IEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
}