using AIWallet.Core.Entities.Common;
using Microsoft.AspNetCore.Identity;

namespace AIWallet.Core.Entities; 

public class User : IdentityUser<long>, IEntity<long>
{
    public string FirstName { get; set; } = default!;
    public string? LastName { get; set; }
    public string? Code { get; set; }
    public string FullName => LastName + " " + FirstName;

    public ICollection<Expense> Expenses { get; set; } = default!;
    public ICollection<Budget> Budgets { get; set; } = default!;
    public ICollection<Income> Incomes { get; set; } = default!;
    public ICollection<TransactionLog> TransactionLogs { get; set; } = default!;
}