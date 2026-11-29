using VAS.Core.Entities;
using VAS.Core.Identity;

namespace VAS.Commands;

/// <summary>
/// Transakce zabalující jeden nebo více commandů. Je reverzibilní (undo/redo).
/// Žádný command není perzistován bez úspěšného commitnutí transakce.
/// Transakce také sleduje změny pro verze systému.
/// </summary>
public sealed class Transaction
{
    public Guid TransactionId { get; } = Guid.NewGuid();
    public List<Command> Commands { get; } = new();
    public List<Change> Changes { get; } = new();
    public bool IsCommitted { get; private set; }
    public bool IsRolledBack { get; private set; }

    public void AddCommand(Command command) => Commands.Add(command);

    public void AddChange(Change change) => Changes.Add(change);

    public void MarkCommitted() => IsCommitted = true;

    public void MarkRolledBack() => IsRolledBack = true;

    /// <summary>
    /// Undo this transaction - reverts all changes in reverse order.
    /// </summary>
    public void Undo()
    {
        if (IsRolledBack) return;
        if (!IsCommitted) throw new InvalidOperationException("Transaction must be committed before undo");

        // Apply changes in reverse order
        for (int i = Changes.Count - 1; i >= 0; i--)
        {
            var change = Changes[i];
            // TODO: Implement actual undo logic based on change type
            // This would revert the entity to its previous state
        }

        MarkRolledBack();
    }

    /// <summary>
    /// Redo this transaction - re-applies all changes.
    /// </summary>
    public void Redo()
    {
        if (!IsRolledBack) return;
        if (!IsCommitted) throw new InvalidOperationException("Transaction must be committed before redo");

        // Apply changes in forward order
        foreach (var change in Changes)
        {
            // TODO: Implement actual redo logic based on change type
            // This would re-apply the change
        }

        MarkCommitted();
    }
}