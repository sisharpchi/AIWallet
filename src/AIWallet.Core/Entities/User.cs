using AIWallet.Core.Entities.Common;
using Microsoft.AspNetCore.Identity;

namespace AIWallet.Core.Entities; 

public class User : IdentityUser<long>, IEntity<long>
{
    public string FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Code { get; set; }
    public string FullName => LastName + " " + FirstName;
}