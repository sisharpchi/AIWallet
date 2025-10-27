using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class Expense : IEntity<long>
{
    public long Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = default!;

    public long? CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public long CurrencyId { get; set; } 
    public Currency Currency { get; set; } = default!; 

    public ICollection<Tag> Tags { get; set; } = default!;
}
