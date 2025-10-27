using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class TransactionLog : IEntity<long>
{
    public long Id { get; set; }
    public string Action { get; set; } = default!;
    public string EntityType { get; set; } = default!;
    public long EntityId { get; set; }
    public string Changes { get; set; } = default!;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = default!;
}
