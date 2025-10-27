using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class Tag : IEntity<long>
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Expense> Expenses { get; set; } = default!;
    public ICollection<Income> Incomes { get; set; } = default!;
}
