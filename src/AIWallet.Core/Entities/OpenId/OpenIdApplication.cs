using OpenIddict.EntityFrameworkCore.Models;

namespace AIWallet.Core.Entities.OpenId;

public class OpenIdApplication : OpenIddictEntityFrameworkCoreApplication<long, OpenIdAuthorization, OpenIdToken>
{
}
