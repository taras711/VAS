namespace VAS.Core.Identity;

/// <summary>
/// Neměnná, globálně unikátní identita entity v IR. Názvy a cesty nejsou identifikátory.
/// </summary>  
public readonly record struct EntityId(Guid Value)
{
    public static EntityId New() => new(Guid.NewGuid());
    public static EntityId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}