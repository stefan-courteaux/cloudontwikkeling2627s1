using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace ShipIt.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(), // name zou hier in moeten zitten
            new IdentityResource("roles", "Roles", [JwtClaimTypes.Role])
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("shipit.pricequotes.api.read"),
            new ApiScope("shipit.pricequotes.api.write"),
        };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
            new Client{
                ClientId = "postman-client", 
                AllowedGrantTypes = GrantTypes.ClientCredentials, 
                ClientSecrets = {
                    new Secret("eenGrootGeheim".Sha256())
                },
                AllowedScopes = { "shipit.pricequotes.api.write", "shipit.pricequotes.api.read" } 
            },
            new Client{ 
                ClientId = "labelclient",
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = {new Secret("secret".Sha256())},
                AllowedScopes = { "shipit.pricequotes.api.read" } 
            },
            new Client {
                ClientId = "webapp-client",
                ClientSecrets = {new Secret("webapp-secret".Sha256())},
                AllowedGrantTypes = GrantTypes.Code,
                AllowedScopes = {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    "shipit.pricequotes.api.read",
                    "roles"
                },
                RedirectUris = { "http://localhost:5173/" }, 
                PostLogoutRedirectUris = { "http://localhost:5173/" }, 
                AllowedCorsOrigins = ["http://localhost:5173"], 
            }                      
        };
}
