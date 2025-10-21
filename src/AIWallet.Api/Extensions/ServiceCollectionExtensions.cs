using AIWallet.Core.Entities.OpenId;
using AIWallet.Infrastructure.Data;
using OpenIddict.Abstractions;

namespace AIWallet.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterOpenIddict(this IServiceCollection services)
    {
        services.AddOpenIddict()
                  // Register the OpenIddict core components.
                  .AddCore(options =>
                  {
                      // Configure OpenIddict to use the Entity Framework Core stores and models.
                      // Note: call ReplaceDefaultEntities() to replace the default OpenIddict entities.
                      options.UseEntityFrameworkCore()
                             .UseDbContext<MainDbContext>()
                             .ReplaceDefaultEntities<OpenIdApplication, OpenIdAuthorization, OpenIdScope, OpenIdToken, long>();

                      // Enable Quartz.NET integration.
                      //  options.UseQuartz();
                  })
                  // Register the OpenIddict server components.
                  .AddServer(options =>
                  {
                      options.RegisterScopes("read", "write", OpenIddictConstants.Scopes.OfflineAccess);
                      // Enable the token endpoint.
                      options.SetTokenEndpointUris("security/oauth/token");

                      // Enable the client credentials flow.
                      options.AllowClientCredentialsFlow()
                             .AllowPasswordFlow()
                                .AllowRefreshTokenFlow();

                      options.AllowPasswordFlow()
                                .AllowRefreshTokenFlow();

                      // Register the signing and encryption credentials.
                      options.AddDevelopmentEncryptionCertificate()
                             .AddDevelopmentSigningCertificate();

                      // Register the ASP.NET Core host and configure the ASP.NET Core-specific options.
                      options.UseAspNetCore()
                              .DisableTransportSecurityRequirement()
                             .EnableTokenEndpointPassthrough();

                      options.SetRefreshTokenLifetime(TimeSpan.FromDays(30));
                      options.SetAccessTokenLifetime(TimeSpan.FromHours(24));
                  })
                  // Register the OpenIddict validation components.
                  .AddValidation(options =>
                  {
                      // Import the configuration from the local OpenIddict server instance.
                      options.UseLocalServer();

                      // Register the ASP.NET Core host.
                      options.UseAspNetCore();
                  });
        return services;
    }
}
