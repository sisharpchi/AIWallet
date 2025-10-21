using OpenIddict.EntityFrameworkCore.Models;

namespace AIWallet.Core.Entities.OpenId;

public class OpenIdAuthorization : OpenIddictEntityFrameworkCoreAuthorization<long, OpenIdApplication, OpenIdToken>
{
}
