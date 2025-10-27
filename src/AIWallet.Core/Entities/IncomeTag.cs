using AIWallet.Core.Entities.Common;

namespace AIWallet.Core.Entities;

public class IncomeTag : IEntity<long>
{
    public long Id { get; set; }

    public long IncomeId { get; set; }
    public Income Income { get; set; } = default!;

    public long TagId { get; set; }
    public Tag Tag { get; set; } = default!;
}
