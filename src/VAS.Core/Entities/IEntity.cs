using VAS.Core.Identity;

namespace VAS.Core.Entities;

/// <summary>
/// Základní kontrakt pro všechny entity v Interní Reprezentaci (IR).
/// Každá entita má neměnné ID, datum vytvoření a volitelné datum poslední úpravy.
/// </summary>
public interface IEntity
{
    EntityId Id { get; }
    DateTimeOffset CreatedAt { get; }
    DateTimeOffset? ModifiedAt { get; }
}