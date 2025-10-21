using OpenIddict.EntityFrameworkCore.Models;

namespace AIWallet.Core.Entities.OpenId;

public class OpenIdToken : OpenIddictEntityFrameworkCoreToken<long, OpenIdApplication,OpenIdAuthorization>
{
}
