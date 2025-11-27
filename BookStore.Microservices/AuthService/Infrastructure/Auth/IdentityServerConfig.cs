using Duende.IdentityServer.Models;
using Duende.IdentityServer;

namespace AuthService.Infrastructure.Auth;

public static class IdentityServerConfig
{
    public static IEnumerable<ApiScope> ApiScopes() => new List<ApiScope> { new ApiScope("bookstore_api","BookStore API") };
    public static IEnumerable<Client> Clients() => new List<Client> {
        new Client {
            ClientId = "bookstore_client",
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedScopes = { "bookstore_api" }
        }
    };
    public static IEnumerable<IdentityResource> IdentityResources() => new List<IdentityResource> { new IdentityResources.OpenId(), new IdentityResources.Profile() };
}
