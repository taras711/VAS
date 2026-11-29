namespace VAS.Storage;

/// <summary>
/// Abstraktní úložiště pro perzistenci entit IR (VPF formát, databáze, souborový systém).
/// </summary>
public interface IStorage
{
    Task SaveAsync<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class;
    Task<TEntity?> LoadAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class;
    Task DeleteAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class;
    Task<bool> ExistsAsync<TEntity>(Guid id, CancellationToken ct = default) where TEntity : class;
}