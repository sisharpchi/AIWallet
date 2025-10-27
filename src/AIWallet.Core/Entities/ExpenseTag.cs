using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class ExpenseTag : IEntity<long>
{
    public long Id { get; set; }

    public long ExpenseId { get; set; }
    public Expense Expense { get; set; } = default!;

    public long TagId { get; set; }
    public Tag Tag { get; set; } = default!;
}
