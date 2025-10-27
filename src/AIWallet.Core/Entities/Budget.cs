using AIWallet.Core.Entities.Common;
using AIWallet.Core.Enumerations;

namespace AIWallet.Core.Entities;

public class Budget : IEntity<long>
{
    public long Id { get; set; }
    public string Title { get; set; } = default!;
    public decimal Amount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsRecurring { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public PeriodType PeriodType { get; set; } = PeriodType.Monthly;
    public bool IsDeleted { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = default!;

    public long CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}
