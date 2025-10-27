using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class Category : IEntity<long>
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Expense> Expenses { get; set; } = default!;
    public ICollection<Budget> Budgets { get; set; } = default!;
}
